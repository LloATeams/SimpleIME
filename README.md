# GeoGwo输入法

Windows 11 风格的简洁输入法，使用 WPF 和 C# 开发。

## 功能特性

- Windows 11 设计风格（毛玻璃效果、圆角）
- 拼音输入，支持常用汉字和词组
- SVG 矢量图标
- 快捷键操作
- 热键切换中/英文模式

## 文件结构

```
C:\Users\Administrator\Desktop\SimpleIME\
├── SimpleIME.csproj      # 项目文件
├── Program.cs             # 入口点 + 全局键盘钩子
├── InputWindow.xaml      # Win11 风格 UI
├── InputWindow.xaml.cs   # 窗口逻辑
├── PinyinIME.cs          # 拼音引擎 + 词库
├── IMEContext.cs         # IME 上下文
├── Settings.cs           # 设置管理
├── Resources/            # SVG 图标资源
├── GeoGwoIME.reg        # 注册表配置（双击安装）
├── build.bat             # 编译脚本
├── install.bat          # 安装脚本（需管理员）
└── uninstall.bat        # 卸载脚本（需管理员）
```

## 快速开始

### 编译

```bash
dotnet build -c Release
```

或双击 `build.bat`

### 运行

```
bin\Release\net8.0-windows\GeoGwoIME.exe
```

### 安装为系统输入法

1. 右键 `install.bat` → 以管理员身份运行
2. 或双击 `GeoGwoIME.reg` → 是

然后：
- 打开 设置 → 时间和语言 → 语言和区域
- 选择 中文(简体) → 语言选项
- 点击"添加键盘" → 选择 **GeoGwo输入法**

## 使用说明

| 功能 | 操作 |
|------|------|
| 开启/关闭 | Ctrl+Space |
| 选择候选词 | 1-9 或点击 |
| 确认输入 | 空格 |
| 删除 | Backspace |
| 取消 | Esc |
| 切换中/英文 | 点击设置按钮 |

## 技术栈

- .NET 8.0
- WPF (Windows Presentation Foundation)
- SVG 图标
- 全局键盘钩子

## 开发

```bash
# 还原依赖
dotnet restore

# 调试运行
dotnet run

# 发布
dotnet publish -c Release -r win-x64 --self-contained
```
