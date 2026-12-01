# Gwen 画面助手 — 内部接口约定（UI ↔ 引擎）

本文件是 UI 与引擎之间唯一的契约。两边都按它实现，互不改对方的文件。

## 目录

| 用途 | 路径 |
|---|---|
| 安装目录（程序本体，管理员写入） | `C:\Program Files\Gwen\` |
| 主程序 | `C:\Program Files\Gwen\Gwen的串流助手.exe` |
| 引擎脚本 | `C:\Program Files\Gwen\engine\Gwen.Engine.ps1` 等 |
| 图标 | `C:\Program Files\Gwen\assets\gwen.ico` |
| 数据目录（用户可写，安装时授权） | `C:\ProgramData\Gwen\` |
| 配置 | `C:\ProgramData\Gwen\config.json` |
| 引擎状态快照（UI 轮询这个） | `C:\ProgramData\Gwen\state\status.json` |
| 日志 | `C:\ProgramData\Gwen\state\engine.log`、`watcher.log` |

开发期根目录：`G:\DeepssekWork\Gwen\`，`src\engine\`、`src\ui\`、`build\`、`assets\`。

## config.json

由 UI 负责读写（原子写：先写 `.tmp` 再 Move-Item -Force）。引擎只读。

```jsonc
{
  "version": 1,
  "devices": [
    {
      "id": "dev-8f2a1c",            // 稳定唯一 id（字符串）
      "name": "iPhone Duo",          // 显示名
      "enabled": true,
      "phoneWidth": 1878,            // 手机竖屏物理宽 px
      "phoneHeight": 2670,           // 手机竖屏物理高 px
      "hostWidth": 2670,             // 串流时电脑分辨率（横屏时自动 = phoneHeight）
      "hostHeight": 1878,
      "refreshHz": 120,
      "textScalePercent": 150,       // 100 - 200
      "showTaskbar": true,           // 串流时是否显示任务栏：true=始终显示，false=自动隐藏
      "matchColorSpace": false,      // 已废弃：HDR 自动切换已移除，保留字段只为兼容旧配置
      "restoreIcons": true,
      "matchIps": ["192.168.1.143"], // 这些客户端 IP 命中本设备配置；空数组 = 任意客户端
      "createdAt": "2026-11-30T23:40:00+08:00" // 设备添加时间；只有它之后的配对/连接才会自动记录 IP
    }
  ],
  "global": {
    "watch": {
      "logPath": "auto",             // "auto" 或绝对路径
      "pollMs": 600,
      "startDebounceMs": 1000,
      "stopDebounceMs": 2000,
      "processName": "sunshine",
      "clientPorts": [48010]         // 只放「串流」端口；47984/47989 是控制通道，配对也会用，永远不算串流
    },
    "engine": {
      "autoStart": true,             // 登录自启 watcher
      "bridgeEnabled": true,         // 锁屏时用 SYSTEM 桥改分辨率
      "fallbackToClosestMode": true, // 目标分辨率不存在时退到最接近的
      "autoResolution": true,        // 概览页「自适应分辨率」开关；false=串流时保持电脑当前分辨率
      "monitorOff": false            // 概览页「串流时关闭电脑显示器」开关；DPMS 关屏，不影响采集
    }
  }
}
```

首次安装不带任何设备（用户自己在「设备」页添加）。
`createdAt` 缺失时 UI 读入时按“当前时间”兜底，避免旧连接抢注新加的设备。
`global.sunshine` 保存 Sunshine 后台账号（`user`）与 DPAPI（CurrentUser）加密的
`secret`（明文是 `user + "\n" + password`），以及内置控制台语言 `locale`（`zh` 默认 / `en`）。

## state 目录约定

| 文件 | 写入方 | 用途 |
|---|---|---|
| `status.json` | watcher | UI 轮询的状态快照 |
| `heartbeat.txt` / `watcher.pid` | watcher | 存活判定 |
| `client.json` | watcher | 串流中客户端的 IP（`{ip,at,port}`），`Begin` 用它选设备 |
| `pair-client.json` | watcher | 最近在控制通道（47984/47989）出现的客户端 IP（`{ip,port,at}`）；仅作配对 IP 兜底，配对提醒改由 `/api/pin` 判断 |
| `engine-paused` | 引擎 `StopEngine` | 「停止检测」标记：开机自启和看门狗看到它就保持停止，`StartEngine` 会删掉 |
| `engine-stop-request` | 引擎 `StopEngine` | 让无法直接结束的 watcher 自己在下一轮退出（随后删除） |

## 引擎 CLI

调用方式（UI 用 CREATE_NO_WINDOW 启 powershell，读 stdout）：

```
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "C:\Program Files\Gwen\engine\Gwen.Engine.ps1" -Action <动作> [参数]
```

| Action | 说明 | 输出 |
|---|---|---|
| `Status -Json` | 读一次实时状态并回写 status.json，同时打印 JSON | 见下 |
| `Modes -Json` | 当前显示器所有可用模式 | `[{"text":"2670x1878@120","width":2670,"height":1878,"hz":120}]` |
| `Begin [-DeviceId id] [-Force]` | 立即进入串流布局（手动测试用） | exit 0 成功 |
| `End` | 立即还原 | exit 0 |
| `StartEngine` | 启动常驻 watcher（无窗口）；同时清掉 `engine-paused` / `engine-stop-request` | exit 0 |
| `StopEngine` | 停掉 watcher 并写 `engine-paused`（保持停止；看门狗/开机自启都会尊重它） | exit 0 |
| `DetectClient -Json` | 报最近客户端地址：先 `pair-client.json`，再 `client.json`，最后实时 TCP | `{"ok":true,"ip":"192.168.1.23","source":"pairing","at":"..."}` |
| `DetectSunshine` | 探测 Sunshine 日志路径 | 路径字符串或空 |

退出码：0 成功 / 2 目标模式不可用 / 4 部分还原失败 / 其它 = 失败。

## status.json（引擎写，UI 每 ~1s 读一次）

```jsonc
{
  "updatedAt": "2026-11-30T20:15:00+08:00",
  "engineRunning": true,        // watcher 进程存活（心跳 20s 内）
  "inflight": false,            // 是否处于串流布局
  "deviceName": "iPhone Duo",   // 当前/上次命中的设备名
  "mode": "3840x2160@240",      // 当前显示模式
  "textScale": 100,
  "taskbarAutoHide": true,
  "locked": false,
  "bridgeAlive": true,
  "bridgeInstalled": true,
  "sunshinePath": "C:\\Program Files\\Sunshine\\config\\sunshine.log",
  "sunshineFound": true,
  "lastEvent": { "at": "2026-11-30T20:14:58+08:00", "text": "串流结束，已还原" },
  "version": "1.0.0"
}
```

UI 判定「引擎未运行」：`engineRunning=false` 或文件 15 秒没更新。
`status.json` 不存在 → 显示「引擎未安装」。

## UI 必须做到的行为

1. 启动时读 config.json（不存在则用内置默认值并写盘）。
2. 每 1 秒读 status.json，刷新状态区（运行中/已停止、当前分辨率、文本缩放、锁屏、桥接）。
3. 设备页：新增/删除/复制设备；改任意字段立即写盘（防抖 400ms）；`phoneWidth/phoneHeight` 变化时自动推导
   `hostWidth=phoneHeight`、`hostHeight=phoneWidth`（横屏串流），用户手动改过 host 后不再自动覆盖（每设备一个标记）。
4. 分辨率选择：拉 `Modes -Json` 填下拉框（去重、按像素数降序），同时允许手填；若当前 host 分辨率不在列表里，
   显示提示「该分辨率在当前显卡上不存在，需要先添加自定义分辨率」。
5. 文本缩放：100–200% 滑块（步进 10）。
6. 开关：串流时开启任务栏（开启=任务栏始终显示，关闭=串流时自动隐藏）、还原图标、随 Windows 启动、锁屏时也切换（桥）。HDR 自动切换已移除。
7. 按钮：安装或修复 / 卸载。**没有检测启停按钮**：watcher 常驻自动工作，概览页顶部只显示「待机中/正在串流 · 目标设备与分辨率」。
   概览页 hero 区另有「自适应分辨率」「串流时关闭电脑显示器」两个开关（全局设置，见 config 的 global.engine）。
   旧版「快捷操作」卡片（手动切换/结束还原/日志/安装）已从概览主页移除。
8. 托盘：**只有一个托盘图标（串流助手）**。关闭窗口缩到托盘；左键单击显示窗口，右键菜单
   「打开、打开配对页、立即应用、立即还原、退出」。Sunshine 自带托盘/提醒由安装器写入
   `sunshine.conf` 的 `system_tray = disabled` 关掉；软件启动后通过 `GET /api/config` 自检，
   发现被改回 `enabled` 或语言不一致时用 `POST /api/config` + `POST /api/restart` 自动恢复
   （串流中推迟到下次启动）。
9. 单实例：重复启动时激活已有窗口。
10. 通知（全部中文、由串流助手发）：`status.json` 的 `inflight` 由假变真 → 「开始串流：…」，
    真变假 → 「串流结束：已还原…」；每 2 秒 `GET /api/pin` 发现新的待配对请求 →
    「有设备请求配对：<手机名/IP>」，气泡点击直达配对页。
11. 配对流程：**应用内不再输入 PIN**。概览「配对手机」只有「打开配对页」「登录 Sunshine 后台」；
    配对页是内置控制台的 `/pin` 页面（选中设备 + 输入手机上的 4 位 PIN + 发送）。
    配对成功靠 `/api/clients/list` 数量增加发现（4 秒轮询），弹窗 `DeviceAssignDialog`：
    - 保存为新设备：填名称/手机分辨率/刷新率/文本缩放/串流时是否显示任务栏/IP，写入 devices（带 `createdAt`）；
      **手机分辨率输入框默认留空**，不继承上一台设备的值。可点「选择型号…」打开机型选择器
      （`PhonePresets`：iPhone / iPad / 折叠屏内屏），选中后自动填分辨率与刷新率，支持搜索。
    - 加入已有设备：把当前手机 IP 写进选中的旧设备 `matchIps`（不改旧设备参数）
    - 取消：不保存，稍后可在设备页手动处理
    默认设备名取 `/api/clients/list` 里最新的手机名；IP 优先用配对请求里的地址。
12. 内置控制台语言：设置页「控制台语言」中文/English，写 `global.sunshine.locale` 后
    通过 `POST /api/config` 写 `locale`、`POST /api/restart` 重启 Sunshine（约 30 秒）。
13. 启动时等待 Sunshine：控制台页面导航前先 `GET /api/configLocale` 探测，未就绪则显示
    「正在启动 Sunshine」并自动重试（最多约 60 秒），不直接显示连接错误页。安装脚本结束前
    也会轮询该接口直到就绪。WebView2 崩溃（`ProcessFailed`，浏览器进程已不可恢复）时会丢弃旧控件、
    重建一个新的 WebView2 并重新初始化登录；导航后 DOM 空白则最多自动 reload 3 次。
14. 账号提醒：没有保存 Sunshine 凭据时概览顶部显示「还没有注册 Sunshine 后台账号」提醒条；
    「注册账号」弹窗直接 `POST /api/password {newUsername,newPassword,confirmNewPassword}`，
    成功后保存凭据（DPAPI）并应用控制台设置。
15. Windows 通知：AUMID=`Gwen.StreamAssistant`，开始菜单快捷方式带 AUMID，`AppUserModelId`
    注册 `CustomActivator`；事件（开始/结束/配对请求）先写 `state\last-toast.json` 的 page，
    再调用 `engine\Notify-Toast.ps1` 发 Toast。点击通知时 Windows 拉起 `exe -ToastActivated`，
    该模式按 last-toast 的 page 写 `state\goto-page.txt` 并广播激活主窗口（未运行则启动主程序），
    主窗口消费后跳页：`console-pin`→配对页，其余→概览。安装器末尾注册 AUMID 快捷方式。
16. 内置控制台换肤与连接自愈：WebView2 初始化后 `AddScriptToExecuteOnDocumentCreatedAsync` 注入一段只做
    视觉覆盖的 CSS/JS（不修改 Sunshine 页面逻辑、不隐藏任何功能控件）：覆盖 Sunshine 的
    `--color-*`/`--navbar-*` 变量为 Gwen 深色配色（#0E1015 / #222836 / #4A8FE7 / #7A6BE8），
    隐藏 `.navbar-brand img` 与官方 logo 图片，用 `assets\gwen-512.png`（运行时缩放后转 base64）做导航栏
    图标与 favicon，标题改为「Gwen 串流助手 · 控制台」。注入层保持轻量（无固定背景/大图水印/整页渐变）。
    WebView2 是 HwndHost，永远绘制在 WPF 元素之上，WPF 覆盖层盖不住 Edge 自带报错页；因此导航失败时
    改为在 WebView2 内部 `NavigateToString` 一张 Gwen 深色提示页（图标+转圈+「Sunshine 正在启动…／
    连接中断，正在自动重连…」），并用自动重试在 Sunshine 就绪后回到后台。页面注入的 fetch/XHR 钩子把
    连续失败 postMessage 回宿主，`/api/configLocale` 恢复后自动 `Reload()`；页面长任务耗时写入 `ui.log`。
    本软件主动 `POST /api/restart` 前会先让控制台进入「Sunshine 正在重启…」状态，重启期间不闪错误页。
17. 桌面图标「能不动就不动」：Begin 切完分辨率后先判断原始像素坐标连同图标格子能否全部放进新桌面；
    放得下 → 原样应用原坐标（日志 `icons fit ... original layout kept untouched`），串流期间布局与串流前一致；
    放不下 → 按原阅读顺序从**左上角**列优先重排（不再居中堆在屏幕中间），格子大小用 `LVM_GETITEMSPACING`，
    不重叠/不越界；End 精确恢复快照坐标。
18. 串流关显示器：**不能用 DPMS**。实测 `SendMessageTimeout(..., SC_MONITORPOWER, 2, ...)` 关屏后
    Windows/DWM 停止出帧，Sunshine DXGI 桌面复制卡住（日志反复 encoder teardown / `DuplicateOutput failed`），
    手机端黑屏且输入无效。现在用 DDC/CI 切输入源：`engine\lib\monitor.ps1` 通过 `dxva2.dll`
    （`GetPhysicalMonitorsFromHMONITOR` + `GetVCPFeatureAndVCPFeatureReply`/`SetVCPFeature`，VCP 0x60）
    把显示器从当前输入（本机 DP 0x0F）切到空闲输入（HDMI1 0x11），面板无信号变黑/待机，但 Windows 仍
    正常渲染，采集和输入不受影响（实测切换全过程中 Sunshine 日志 0 报错、宿主光标可被注入输入移动）。
    「串流关屏方式」设置页可选自动或指定接口；`global.engine.monitorBlankInput` 保存选择（0=自动，否则
    VCP 0x60 值）。引擎新增 `MonitorInputs -Json` 动作返回 `{ok,current,supported:[{value,name}],preferred,reason}`，
    设置页据此渲染选项；串流中修改时 `Monitor` 动作会检测 target 与 preferred 不一致并重新切换。
    原输入口写入 `state\monitor-off.json`（original/target），End 与 keeper 都据此恢复；DDC 不可用时
    直接跳过关屏且不影响串流。keeper（`engine\Gwen.MonitorOff.ps1`，类型 `GwenKeeperV2.Keeper`）
    每 0.9s 校验输入口（被改回就重切），低级钩子连续 2 次真实鼠标/键盘判定人回到电脑前 → 退出并恢复；
    用户手动切回原输入也会停止对抗。退出条件（stop-flag / inflight-gone / config-off / heartbeat-stale>90s /
    6h）一律恢复输入口；watcher 启动和每 15s 还会清理残留 `monitor-off.json` 兜底。`Monitor` 动作供
    watcher 在配置变化时即时应用（串流中切换立即生效）。End 先让 keeper 优雅退出（最多等 6s，其退出路径
    自己恢复输入），引擎再调用一次 `Invoke-DisplayWake` 兜底。
20. 串流之外绝不改分辨率 + 桥接请求生命周期：`BridgeWorker.ps1` 启动时若发现 `bridge\req.txt`
    存在且修改时间超过 45 秒，直接删除并写 `discarded stale mode request`（请求方早已退出，绝不能重放）；
    每条请求处理完立刻删除 `req.txt`；请求第 5 个字段为 persist（0/1，缺省 0），worker 的
    `SetModeRaw/ApplyEx` 按该标志决定是否 `CDS_UPDATEREGISTRY`。`Invoke-BridgeMode` 带 `-Persist`
    参数并写入该字段（Begin 传 false，End 恢复传 true）。
    `InitDesktop` 动作改为**只报告**（`INIT desktop ok/report ... no change`），禁止在启动时改分辨率或图标；
    Begin 检测到桌面处于残留手机分辨率时不再预先切换，而是记录基线为 `meta.modeBefore`，并在 meta 里保存
    `snapshotMode`（快照时的真实模式）；End 若发现 `Current != modeBefore`（快照本身是残留模式）则用
    `SetMode(modeBefore, persist=true)` 强制还原，并在图标恢复失败时用 `state\desktop-icons\iconpos.json`
    兜底（该文件只在快照模式==桌面基线时由 End 更新）。
21. 开机后分辨率被串流模式占用（修复）：串流模式通过 `SetMode(..., persist=false)`（`CDS_UPDATEREGISTRY`
    不置位）动态应用，桥接 worker 的 `req.txt` 增加第 5 个字段 persist（0/1），避免把手机分辨率写进
    Windows 显示注册表；End 恢复桌面模式后再用 `SetMode(modeBefore, persist=true)` 显式写回。
    `state\desktop-baseline.json` 保存桌面基线（End 成功写 `meta.modeBefore`；`InitDesktop` 首次可从最近快照的
    `modeBefore` 推导，排除配置里的手机分辨率；再不行取显示器最大模式）。`state\last-stream-mode.json`
    在 Begin 应用模式后写入实际模式、End 成功/基线恢复后删除，用于识别崩溃/断电后的残留模式。
    新引擎动作 `InitDesktop`：无 inflight 时执行基线恢复（`Restore-LeftoverStreamMode`），并恢复基线快照里的
    图标位置（69/69）；watcher 启动流程在 self-heal 的 End 之后调用它。
21. 任务栏开关语义：Begin 时 `showTaskbar=true` → 关闭自动隐藏（任务栏始终显示）；`false` → 打开自动隐藏。
    End 用 Begin 前快照的 `autoHide` 状态还原。
11. 启动时自动 `StartEngine`（watcher 常驻）；安装器用 Limited 计划任务启动 watcher，
    避免需要管理员权限。

## 编译

`build\build-ui.ps1` 会把 `src\ui\GwenApp.cs` 编译成 `build\out\Gwen的串流助手.exe`：

```
csc.exe /nologo /target:winexe /platform:anycpu /optimize+ /win32icon:assets\gwen.ico
        /r:System.dll /r:System.Core.dll /r:System.Xaml.dll /r:System.Drawing.dll
        /r:<WPF>\PresentationFramework.dll /r:<WPF>\PresentationCore.dll /r:<WPF>\WindowsBase.dll
        src\ui\GwenApp.cs
```

约束：仅用 .NET Framework 4.8 自带程序集；不引第三方包；不支持 XAML 编译，界面全部用 C# 代码构建。
`Gwen的串流助手.exe --selftest` 必须在 2.5 秒内自动退出并返回 0（给自动化冒烟测试用）。
