# DisplaySwitcher · 显示器分辨率助手

一个轻量的 Windows 桌面工具：选择显示器，一键调整分辨率或还原至最高分辨率，同时自动设置各活动屏幕的最高刷新率。适合游戏前后切换桌面显示模式。

![DisplaySwitcher](assets/DisplaySwitcher.png)

## 功能

- 随时选择显示器，支持刷新设备列表。
- 从驱动支持的模式中选择目标分辨率。
- 按显示器记忆上次选择，重启后继续使用；还原操作不会覆盖偏好。
- 一键还原所选屏幕的最高分辨率，不限定 1080p、2K 或 4K。
- 所有活动屏幕使用对应分辨率下的最高逐行刷新率。
- 点击直接生效，无二次确认或定时回退；应用失败时尝试恢复原设置。


## 下载

[下载 Windows EXE](https://github.com/Pecky-0/DisplaySwitcher/releases/latest/download/DisplaySwitcher.exe) · [全部版本与校验文件](https://github.com/Pecky-0/DisplaySwitcher/releases)

下载后直接运行，无需安装。

## 使用

在 Windows 桌面运行 `DisplaySwitcher.exe`，无需安装。开发环境使用 Windows 和 .NET Framework 4.x；其他硬件组合尚未全面验证。

1. 在“选择显示器”中选择要调整的屏幕。
2. 在“目标分辨率”中选择模式，点击“调整分辨率”。
3. 结束游戏后点击“还原至最高分辨率”。
4. 插拔显示器后点击“刷新列表”。

首次优先选择 1600 × 900；之后优先使用记忆的选择。偏好存储在 EXE 旁的 `resolution-preferences.xml`，请将软件放在可写目录。删除该文件可重置偏好。分发时无需携带这个个人配置文件。

## 模式选择规则

“最高分辨率”指驱动枚举的模式中，当前色深下像素总数（宽 × 高）最大的逐行分辨率；总数相同优先选择更大的宽度，再选择该分辨率下的最高刷新率。

这不一定是面板原生或 Windows 推荐分辨率：显卡启用超采样、自定义模式时，这些模式也会参与排序。软件不创建自定义模式、不超频。

调整所选屏幕时，其他活动屏幕保持原分辨率和位置，但刷新率也会设为各自当前分辨率下的最高值。刷新率使用驱动报告的整数 Hz。游戏独占全屏可能覆盖桌面设置，建议先退出游戏或切回桌面再操作。

## 从源码构建

无需 NuGet 依赖。在 Windows PowerShell 中运行：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

脚本使用 Windows .NET Framework 自带的 C# 编译器，输出根目录的 `DisplaySwitcher.exe`，并运行只读检查。构建脚本仅用于开发，日常使用直接启动 EXE。

```text
src/DisplayApp.cs       WinForms 界面、偏好与切换逻辑
src/DisplayNative.cs    Windows 显示 API 封装
build.ps1              编译与只读检查
README.md              使用和开发说明
LICENSE                MIT 许可证
```

## 验证与问题反馈

`DisplaySwitcher.exe --check` 检查原生结构大小、活动显示器与模式读取，不改变分辨率。已通过本机构建及读取检查；不同显卡、连接方式、多屏布局仍需实机验证，驱动枚举模式不保证一定能够成功应用。

如出现错误，请提交 Issue 并附上：Windows 版本、显卡与驱动版本、显示器型号、连接方式、当前/目标分辨率与完整错误提示。请不要上传个人偏好文件。

错误 `-2` 表示驱动不支持提交的显示模式组合；`-1` 表示驱动无法完成该模式请求。还原失败时可通过 Windows 显示设置手动调整。本工具没有定时回退确认，成功切换后不会自动恢复。

## 许可证

使用 [MIT License](LICENSE)，允许使用、修改和再分发。

## 桌面图标

EXE 已内置多尺寸图标。右键 EXE，选择“发送到 → 桌面快捷方式”即可使用。已有快捷方式可在属性中选择 `assets/DisplaySwitcher.ico` 更换图标。

图标源文件位于 assets，运行 build-icon.ps1 可重新生成 PNG 和 ICO；再运行 build.ps1 将图标嵌入 EXE。