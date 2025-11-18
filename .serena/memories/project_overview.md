# 小学智慧教育APP (SmartEduApp) - 项目概览

## 项目目的
这是一个面向小学生的智慧教育应用程序，提供语文、数学、英语三科的学习辅导，以及科学探索、艺术创作、编程思维等兴趣培养模块。应用采用纯本地化设计，所有数据存储在设备本地，无需网络连接。

## 技术栈
- **框架**: .NET 8 + .NET MAUI (Multi-platform App UI)
- **目标平台**: Android (API 21+), iOS (11.0+), Windows (10.0.17763+)
- **数据库**: SQLite (sqlite-net-pcl)
- **架构模式**: MVVM (Model-View-ViewModel)
- **MVVM工具**: CommunityToolkit.Mvvm
- **UI增强**: CommunityToolkit.Maui, SkiaSharp
- **音频**: Plugin.Maui.Audio
- **依赖注入**: Microsoft.Extensions.DependencyInjection

## 核心功能模块
1. **学习辅导模块**: 语文、数学、英语学习内容
2. **兴趣培养模块**: 科学探索、艺术创作、编程思维
3. **课程训练模块**: 同步课程、专项训练、学习计划
4. **家长中心**: 学习报告、进度追踪、系统设置
5. **激励系统**: 积分、成就、等级

## 项目结构
```
SmartEduApp/
├── Models/          - 数据模型（Domain, DTOs）
├── ViewModels/      - MVVM视图模型
├── Views/           - XAML页面视图
├── Services/        - 业务服务层
├── Repositories/    - 数据访问层
├── Database/        - 数据库配置和迁移
├── Helpers/         - 辅助工具类
├── Extensions/      - 扩展方法
├── Controls/        - 自定义控件
├── Converters/      - 值转换器
├── Behaviors/       - 行为
├── Resources/       - 资源文件（样式、图片、字体）
└── Platforms/       - 平台特定代码
```

## 开发环境
- Windows 10 系统
- Visual Studio 2022
- .NET 8 SDK
