# 第三方声明（Third-Party Notices）

本项目（MIT 许可证）在安装包里附带/引用了以下第三方组件。**这些组件不属于本项目，版权归各自作者所有。**

## 1. Sunshine（附带安装程序，仅发布包）

- 项目：Sunshine — Self-hosted game stream host for Moonlight
- 作者：LizardByte（https://github.com/LizardByte/Sunshine）
- 许可证：**GNU General Public License v3.0**
- 附带版本：`v2026.914.233613`（官方 Windows AMD64 MSI，**未做任何修改**）
- 下载来源：https://github.com/LizardByte/Sunshine/releases/tag/v2026.914.233613
- 对应源码：https://github.com/LizardByte/Sunshine/tree/v2026.914.233613
- 许可证全文随发布包提供：`vendor/Sunshine-LICENSE.txt`（也可在 https://www.gnu.org/licenses/gpl-3.0.html 查看）

说明：

- 本项目的源码不包含 Sunshine 的任何代码；运行时只读取 Sunshine 的日志（判断串流开始/结束）并调用其 HTTP API。
- 安装包里的 MSI 原样附带，仅通过 `msiexec /qn` 静默安装；GPL-3.0 要求分发时提供对应源码，上面的链接即对应版本的完整源码。
- 如果不需要附带安装包，可以从发布包中删除 `vendor/` 目录，软件功能不受影响（需自行安装 Sunshine）。

## 2. Microsoft Edge WebView2

- 用途：内置 Sunshine 后台的浏览器内核（构建引用 SDK DLL）
- 作者：Microsoft Corporation
- 许可证：Microsoft 软件许可条款（分发运行时由用户的 Windows 系统提供/安装程序引导安装）
- 参考：https://learn.microsoft.com/microsoft-edge/webview2/

本项目在 `lib/webview2/` 中附带 WebView2 SDK 的引用 DLL 用于构建，不修改其代码。

## 3. Moonlight（手机端，不随本项目分发）

- 项目：Moonlight — GameStream client
- 作者：Moonlight Stream 社区（https://github.com/moonlight-stream）
- 许可证：GPL-3.0
- 用户需在自己的手机/平板上自行安装 Moonlight 或兼容客户端（如 VoidLink）。

## 4. 其他

- Sunshine 内置网页后台使用的 Bootstrap / Vue 等前端库由 Sunshine 项目自带，不属于本项目代码。
- 本项目图标与界面美术资源为本项目原创（`assets/`）。
