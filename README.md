# Xiaomi Earbuds HQ · 小米耳机 Windows 中文增强版

在 Windows 上切换降噪和通透，也能让不需要耳机麦克风的人一键停用蓝牙免提通道。

**[下载 Windows x64 版](https://github.com/ZhonY777/XiaomiEarbuds-HQ/releases/latest/download/XiaomiEarbuds-HQ.exe)** · [版本说明与校验值](https://github.com/ZhonY777/XiaomiEarbuds-HQ/releases/latest) · [反馈问题](https://github.com/ZhonY777/XiaomiEarbuds-HQ/issues)

> 特别感谢 **[Apechi](https://github.com/Apechi)** 开源 [XiaomayEarbudsWin](https://github.com/Apechi/XiaomayEarbudsWin)。耳机识别、蓝牙通信、降噪与通透控制、电量显示、均衡器、手势设置及原有界面都来自原项目。感谢作者把这些原本常常要掏出手机才能操作的功能带到 Windows，也感谢作者公开协议文档和源代码。欢迎到[原仓库](https://github.com/Apechi/XiaomayEarbudsWin)给作者点一颗 Star。

本项目基于上游 [v0.1.1](https://github.com/Apechi/XiaomayEarbudsWin/releases/tag/v0.1.1)，独立维护**简体中文汉化、HQ 高音质模式和集成启动器**。本项目与小米、Redmi 无隶属关系，增强版由本仓库维护。

## 为什么开发 HQ

最初只是想在电脑上调一下耳机降噪。用上原作者的客户端后，REDMI Buds 8 Pro 切换时有提示音，降噪和通透也确实生效了。但日常听歌时还有一个更让人困惑的问题。

**耳机明明还连着，音乐却突然像隔着房间传来的外放，声音空、闷，左右声道也挤在了一起。** 更奇怪的是，打开 Windows 的声音设置，来回拖几次麦克风音量，有时又恢复了。

这个现象让我们开始检查录音设备。在测试机上，同一副耳机既有立体声播放通道，又有一对标着 Hands-Free 的录音和播放通道。当时，系统的默认通信输入正好指向耳机麦克风。

按照[微软对经典蓝牙音频的说明](https://learn.microsoft.com/windows-hardware/drivers/bluetooth/bluetooth-classic-audio)，A2DP 用于立体声播放。调用蓝牙耳机麦克风，或创建特定的通信播放流，可能让 Windows 切到 HFP。此时录音和播放共用单声道语音链路，连正在播放的音乐也会受影响。这与当时的听感吻合。我们没有捕获故障瞬间的协议切换，也没有证据证明拖动滑块或双设备连接就是根因。

既然平时只用耳机听声音，笔记本也有麦克风，能不能让电脑少选一条容易出问题的通道？这就是 HQ 的起点。它把逐个寻找、停用和恢复免提设备的过程做成一个开关。HQ 保留原有立体声播放路径，不改变编码器、码率、均衡器或降噪强度。对无线干扰、音源失真等其他原因引起的音质问题，HQ 可能没有效果。

## 使用方法

1. 先从托盘退出已运行的原版或旧版，再启动下载的 XiaomiEarbuds-HQ.exe。请保留这个启动器，直接打开解包后的客户端不会启动 HQ 管理功能。
2. 从主窗口右上角点击蓝色 **HQ 高音质** 按钮，就在加号左侧。也可以双击系统托盘中的蓝色 HQ 图标。
3. 新安装默认关闭。核对列表后选择「开启 HQ」，一次应用于所有匹配的耳机。运行期间每 8 秒复查，包含已记录的离线设备。
4. 需要通话时，先点「关闭 HQ」，再在通话软件中选择耳机麦克风。关闭时只恢复本工具接管的通道。Windows 会自行选择可用输入，需要时请手动指定电脑麦克风。

**开启期间，匹配耳机的蓝牙麦克风无法使用。退出程序不会撤销已写入的 Windows 设置。删除程序前请先关闭 HQ，并核对恢复结果。** 如果已删除，可在 Windows 的「更多声音设置」中分别查看播放和录制设备，显示已禁用的设备，再启用对应的 Hands-Free 项目。

## 这版增加了什么

| 功能 | 覆盖范围 |
| --- | --- |
| 简体中文 | 主界面、设备搜索、状态提示、噪声控制、均衡器、手势、音效和托盘快捷面板。部分原生菜单、标题及底层错误仍可能为英文 |
| HQ 高音质 | 查看并管理蓝牙免提输入和输出，保留立体声和独立 USB 音频 |
| 集成启动器 | 单个 EXE 内置中文客户端，首次运行解包到本机用户目录，另提供独立的 HQ 托盘入口 |

## 兼容性与实测边界

Windows 11 x64 上核对了以下三款耳机共六个免提端点。HQ 按设备名称精确匹配，其他型号或名称不同的驱动不会自动套用。

| 型号 | 验证范围 |
| --- | --- |
| REDMI Buds 8 Pro | 在线验证免提输入和输出停用、立体声保留，实测降噪与通透切换有效 |
| Redmi Buds 6 | 已验证离线记录的两个端点停用，并在开发版验证自动重新停用；未做在线听感测试 |
| REDMI 头戴降噪耳机 | 已验证离线记录的两个蓝牙免提端点停用，保留 USB 通道；未验证耳机控制协议 |

HQ 识别范围和上游蓝牙控制能力相互独立。部分 Windows 驱动只展示统一端点，或使用 LE Audio，此时可能找不到独立的 Hands-Free。不要据此停用唯一的播放设备。

## 构建与实现

本仓库提供增强层源码和构建脚本。完整蓝牙客户端源码见[上游 v0.1.1](https://github.com/Apechi/XiaomayEarbudsWin/tree/v0.1.1)。使用 Windows x64、PowerShell、Node.js 24 和 .NET Framework 4.x 自带的 64 位 C# 编译器。运行客户端需要 WebView2 Runtime。

从上游 v0.1.1 x64 安装包取得未经修改的 app.exe，在仓库根目录运行

~~~powershell
.\build.ps1 -OriginalExe "C:\path\to\app.exe"
~~~

生成文件位于 build\XiaomiEarbuds-HQ.exe。localize.cjs 校验原始 EXE 的 SHA-256，替换指定版本内嵌的前端文案并加入 HQ 按钮。资源布局与版本绑定，切勿直接套用到其他版本。更新请优先使用本仓库 Releases，上游更新可能覆盖增强功能。

HQ.cs 通过 Windows 音频策略接口管理通道。该接口及端点属性可能随系统版本变化。启动器把管理记录保存在 %LOCALAPPDATA%\XiaomiEarbuds-HQ。主窗口按钮通过本机回环地址 127.0.0.1:49871 请求打开设置窗口，音频修改需要在本地窗口确认。若端口被占用，可使用 HQ 托盘入口。

## 许可与鸣谢

遵循 [MIT License](LICENSE)，保留 Copyright (c) 2026 Apechi 及原许可声明。图标和内嵌客户端来自上游。小米和 Redmi 等商标归各自权利人所有。增强版问题请优先提交到本仓库，附上 Windows 版本、耳机型号和复现步骤即可，请隐去蓝牙地址等个人信息。
