# 开发文档（技术细节）

> 面向开发者与二次开发。普通用户请先看 [README](../README.md)。

## 项目结构

```
Gwen/
├─ src/
│  ├─ ui/GwenApp.cs            界面（WPF，纯 C# 代码构建，单文件）
│  └─ engine/                  引擎（PowerShell）
│     ├─ Gwen.Engine.ps1       主入口：Begin / End / Status / Modes / StartEngine / StopEngine
│     │                        / DetectClient / DetectSunshine / FixIcons / Monitor / MonitorInputs / InitDesktop
│     ├─ Gwen.Watcher.ps1      常驻监听（Sunshine 日志 + TCP + 设备匹配）
│     ├─ Gwen.MonitorOff.ps1   关屏 keeper（维持显示器黑屏 / 恢复）
│     ├─ Ensure-Watcher.ps1    看门狗
│     ├─ Spawn-Bridge.ps1      把 SYSTEM 桥送进用户会话
│     ├─ BridgeWorker.ps1      SYSTEM 桥（锁屏时改分辨率）
│     ├─ Start-Watcher.vbs / Start-Watchdog.vbs   无窗口启动器
│     ├─ config.default.json   默认配置（首次安装拷贝到 %ProgramData%\Gwen\config.json）
│     └─ lib/                  native / iconsync / icons / taskbar / appbar / textscale / bridge / config / monitor
├─ install/                    安装、卸载（管理员）
├─ assets/                     图标（gwen.ico 多尺寸、gwen-512.png）
├─ build/                      build-ui.ps1（csc 编译界面）、build-setup.ps1、package.ps1、test-engine.ps1
├─ docs/                       CONTRACT.md（UI↔引擎契约）、使用说明.txt
└─ dist/                       打包产物（不提交到 Git）
```

## 附带的 Sunshine（vendor/）

发布用安装包里附带 Sunshine 官方 Windows 安装程序（GPL-3.0，未修改），安装时：

- 检测到已安装 Sunshine → 跳过，不动用户现有版本与配对
- 没装 → `msiexec /i ... /qn /norestart` 静默安装

文件：`vendor\Sunshine-Windows-AMD64-installer.msi`（v2026.914.233613，SHA256 见 `vendor\SUNSHINE-NOTICE.txt`）、
`vendor\Sunshine-LICENSE.txt`（GPL-3.0 全文）。升级 Sunshine 请手动双击该 MSI（就地升级，保留配置）。

> `vendor/` 目录体积较大，**不提交到 Git 仓库**，只打进 Release 附件。

## 构建

```
# 编译界面（需要 .NET Framework 4.8 的 csc.exe，系统自带）
powershell -ExecutionPolicy Bypass -File build\build-ui.ps1

# 编译安装程序
powershell -ExecutionPolicy Bypass -File build\build-setup.ps1

# 引擎自测（用 devdata 当数据目录，不碰真配置）
$env:GWEN_DATA = Join-Path $PWD 'devdata'   # 或任意临时目录
powershell -ExecutionPolicy Bypass -File src\engine\Gwen.Engine.ps1 -Action Status -Json

# 端到端自动化测试：假 Sunshine 日志驱动 Begin/End，并计时
powershell -ExecutionPolicy Bypass -File build\test-engine.ps1

# 打包（生成 dist\Gwen-Assistant-<版本>.zip）
powershell -ExecutionPolicy Bypass -File build\package.ps1 -Version 1.0.0
```

引擎脚本必须以 **UTF-8 with BOM** 保存（Windows PowerShell 5.1 无 BOM 会按 ANSI 读，
中文字符串会把语法读坏）。

## 关键实现

- **显示模式**：`ChangeDisplaySettingsExW`；串流模式用动态应用（`CDS_UPDATEREGISTRY` 不置位），
  恢复桌面模式时置位写回，避免手机分辨率变成开机默认。
- **锁屏**：Windows 只允许「输入桌面」上的线程改显示设置，锁屏时那是 `WinSta0\Winlogon`，
  只有 SYSTEM 能打开（管理员也不行）。所以引擎改不动就写请求文件给 SYSTEM 桥，
  桥以 SYSTEM 身份跑在用户会话里，绑到输入桌面再改（往返 0.6~0.8 秒）。
  桥的请求文件"消费即删"，启动时丢弃超过 45 秒的旧请求，避免登录时重放旧分辨率。
- **图标**：直接读写桌面 ListView 的图标坐标（`LVM_GETITEMPOSITION` / `LVM_SETITEMPOSITION`），
  跨进程要 `PROCESS_VM_QUERY|READ|WRITE`；同名图标按出现顺序排队配对；
  还原后连查两次，不稳再摆（最多 10 秒）；**结束时总会排一次 5 秒后的后台复检**，
  以防 shell 在模式/explorer 变化后异步重排；锁屏结束则留 pending，解锁后再校验。
  串流开始切完分辨率后先判断原始图标坐标能否完整放进新桌面：放得下就一个都不动；
  放不下才按真实图标格子大小从**左上角**列优先重排（保持阅读顺序、不重叠/不越界），
  结束再精确恢复原始像素位置。
- **图标二次保护**：开始串流时连同桌面视图状态（shell `FFlags` + ListView 样式）一起快照，
  结束时先写回再切模式，explorer 重启后再写回一次，避免「自动排列/对齐网格」被暗中改掉。
  另外维护 `state\desktop-icons\iconpos.json`（上次正常结束的桌面布局），异常残留时兜底。
- **文本缩放**：写 `HKCU\...\Accessibility\TextScaleFactor`，必须重启 explorer 才生效；
  只有缩放值真的变化时才重启 explorer（少一次桌面重排的机会）。
- **任务栏**：`SHAppBarMessage(ABM_GETSTATE/ABM_SETSTATE)` 实时开关（注册表 StuckRects3 在自定义分辨率下不可靠）。
  设备开关「串流时开启任务栏」：开=关掉自动隐藏；关=打开自动隐藏；结束时按快照还原。
- **串流关显示器**：概览页开关（`global.engine.monitorOff`）。**DPMS 关屏和串流不兼容**
  （DPMS 关屏后 DWM 停止出帧，Sunshine 的 DXGI 桌面复制卡住 → 手机黑屏且无法操作）。
  现在用 **DDC/CI 切换显示器输入源**：把物理显示器切到空闲 HDMI 口，面板无信号变黑，
  而 Windows 仍以 DP 正常渲染，采集与手机操作完全不受影响（实测切换期间 Sunshine 0 报错）。
  - 原输入口写入 `state\monitor-off.json`，后台 keeper 维持黑屏（每 0.9s 校验，被改回就重切），
    低级输入钩子识别真人输入（连续 2 次真实鼠标/键盘 → 人回到电脑前，keeper 退出并恢复）。
  - 退出条件都会恢复 PC 输入口：End 写停止标记（引擎兜底恢复一次）、inflight 消失、开关关闭、
    watcher 心跳 >90s、6 小时上限。watcher 启动/每 15s 还会清理残留状态，避免一直黑屏。
  - 设置页「串流关屏方式」可选自动或具体接口（引擎 `MonitorInputs` 动作读取显示器 DDC 能力）。
  - 显示器不支持 DDC/0x60 时跳过关屏并写日志（串流优先）。
- **绝不在串流之外改分辨率**：桌面基线 `state\desktop-baseline.json`；`state\last-stream-mode.json`
  记录本次串流实际应用的模式。Begin 检测到桌面仍是残留手机分辨率时，不预先切换，
  而是把真实基线记为 `modeBefore`；End 用 `SetMode(baseline, persist=true)` 强制还原。
  watcher 启动的 `InitDesktop` **只做报告**，不改分辨率/图标。
- **配对后建设备**：配对请求出现在 Sunshine `/api/pin` 待配对列表时，软件用中文提醒；
  配对成功后按客户端数量变化弹窗保存设备（新设备/并入已有设备），默认设备名取 Sunshine 记录的手机名。
- **只保留一个托盘图标**：安装器把 `sunshine.conf` 的 `system_tray` 设为 `disabled`；开始/结束/配对
  全部由本软件发 Windows 通知（AUMID `Gwen.StreamAssistant`，`CustomActivator`），点通知跳对应页面。
- **内置控制台换肤**：WebView2 `AddScriptToExecuteOnDocumentCreatedAsync` 注入纯视觉覆盖（不改页面逻辑），
  深色配色 + Gwen 图标；WebView2 加 `--no-proxy-server`（避开本地代理导致外部请求挂起）、
  静态资源磁盘缓存（`%LOCALAPPDATA%\Gwen\console-cache`）、导航失败时显示自带深色提示页、
  浏览器进程崩溃自动重建。
- **机型库**：`PhonePresets` 收录 iPhone 全系（含已发布的 18 Pro / 18 Pro Max、iPhone Duo 折叠屏内/外屏、
  17e / 16e）、iPad 全系、折叠设备（Galaxy Z Fold、Mate X 等，取展开内屏）。
- **自适应分辨率开关**：概览页 hero 区可关（`global.engine.autoResolution`，默认 true）。关闭后 Begin
  只写 inflight 状态，不改分辨率/文本缩放/任务栏/图标，End 也无需还原。
- **串流检测**：只看 RTSP 48010 的已建立连接 + 日志里的 `CLIENT CONNECTED/DISCONNECTED`；
  47984/47989 是控制通道（配对也会用），绝不能当串流信号。

## 已知限制

- 目标分辨率必须是显卡已支持的模式。没在列表里的，需要先在显卡控制面板添加自定义分辨率。
- 文本缩放对老式 Win32 程序无效（Windows 自身限制）。
- 多显示器未适配（只处理主显示器）。
- 「串流关屏」依赖显示器 DDC/CI 输入切换，个别显示器/转接器可能不支持。
