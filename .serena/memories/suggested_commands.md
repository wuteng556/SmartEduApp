# 常用开发命令

## .NET / MAUI 命令

### 构建项目
```bash
dotnet build
dotnet build -c Release
```

### 还原 NuGet 包
```bash
dotnet restore
```

### 清理项目
```bash
dotnet clean
```

### 运行项目
```bash
# Android
dotnet build -t:Run -f net8.0-android

# Windows
dotnet build -t:Run -f net8.0-windows10.0.19041.0

# iOS (需要 Mac)
dotnet build -t:Run -f net8.0-ios
```

### 发布项目
```bash
# Android
dotnet publish -f net8.0-android -c Release

# Windows
dotnet publish -f net8.0-windows10.0.19041.0 -c Release

# iOS
dotnet publish -f net8.0-ios -c Release
```

## Windows 系统命令

### 文件操作
```bash
dir              # 列出目录内容
cd <path>        # 切换目录
type <file>      # 显示文件内容
copy <src> <dst> # 复制文件
del <file>       # 删除文件
mkdir <dir>      # 创建目录
```

### 查找和搜索
```bash
dir /s /b *.cs           # 递归查找所有 C# 文件
findstr /s /i "text" *.cs # 在文件中搜索文本
```

## Git 命令（如果使用）
```bash
git status
git add .
git commit -m "message"
git push
git pull
```

## Visual Studio 快捷键
- `Ctrl + Shift + B`: 生成解决方案
- `F5`: 开始调试
- `Ctrl + F5`: 开始执行（不调试）
- `F9`: 设置/取消断点
- `F10`: 单步跳过
- `F11`: 单步进入
