# SmartEduApp 项目技术栈与开发规则

## 项目概述

**项目名称**: 花生的成长学习机（SmartEduApp）
**应用ID**: com.smartedu.app
**版本**: 1.0.0
**目标用户**: 小学生（1-6年级）
**主题色**: 淡红色系 (#F06292, #FCE4EC, #C2185B)

---

## 技术栈

### 核心框架
- **.NET MAUI 8.0.90** - 跨平台UI框架
- **.NET 10.0** - 运行时版本
- **C# 语言** - 开发语言，启用隐式Usings和可空引用类型

### 目标平台
- **Android** (API 21+)
- **Windows 10** (Build 10.0.17763.0+)
- **iOS平台已排除**

### 数据持久化
- **SQLite** - 本地数据库
  - `sqlite-net-pcl 1.8.116` - SQLite ORM
  - `SQLitePCLRaw.bundle_green 2.1.6` - SQLite核心库
- **多数据库架构**:
  - `main.db` - 主数据库（学生、学习记录、成就等）
  - `chinese.db` - 语文学科数据库
  - `math.db` - 数学学科数据库
  - `english.db` - 英语学科数据库
  - `resources.db` - 资源索引数据库

### MVVM与工具库
- **CommunityToolkit.Mvvm 8.2.2** - MVVM框架（支持源生成器）
- **CommunityToolkit.Maui 7.0.1** - MAUI扩展工具库

### UI与图形
- **SkiaSharp.Views.Maui.Controls 2.88.7** - 2D图形渲染库
- **XAML** - UI标记语言

### 其他依赖
- **Newtonsoft.Json 13.0.3** - JSON序列化/反序列化
- **Microsoft.Extensions.Logging.Debug 8.0.0** - 调试日志

---

## 项目架构

### 整体架构模式
采用 **MVVM (Model-View-ViewModel)** 架构模式

```
SmartEduApp/
├── Models/              # 数据模型层
│   └── Domain/          # 领域模型
│       └── Subject/     # 学科相关模型
├── Views/               # 视图层
│   └── Subject/         # 学科页面
├── ViewModels/          # 视图模型层
│   ├── Base/            # 基础ViewModel
│   └── Subject/         # 学科ViewModel
├── Services/            # 业务服务层
│   ├── Data/            # 数据服务
│   ├── Learning/        # 学习引擎服务
│   ├── Achievement/     # 成就服务
│   ├── Progress/        # 进度追踪服务
│   ├── Plan/            # 学习计划服务
│   └── Subject/         # 学科内容服务
├── Repositories/        # 数据仓储层
├── Helpers/             # 辅助类
│   └── Converters/      # 值转换器
├── Platforms/           # 平台特定代码
│   ├── Android/
│   └── Windows/
└── Resources/           # 资源文件
    ├── Images/
    ├── Fonts/
    ├── Raw/
    ├── AppIcon/
    └── Splash/
```

### 分层架构

#### 1. 数据模型层 (Models)
- **职责**: 定义数据结构和领域对象
- **特点**:
  - 使用SQLite特性标记（`[Table]`, `[PrimaryKey]`, `[AutoIncrement]`等）
  - 包含XML文档注释
  - 支持数据验证约束（`[MaxLength]`, `[NotNull]`）

#### 2. 视图层 (Views)
- **职责**: 用户界面展示
- **技术**: XAML + Code-behind
- **特点**:
  - 遵循MAUI页面生命周期
  - 与ViewModel通过绑定进行数据交互

#### 3. 视图模型层 (ViewModels)
- **职责**: 界面逻辑和数据绑定
- **基类**: `BaseViewModel : ObservableObject`
- **特点**:
  - 使用 `[ObservableProperty]` 特性自动生成属性
  - 使用 `[RelayCommand]` 特性自动生成命令
  - 实现生命周期方法（`InitializeAsync`, `OnAppearingAsync`, `OnDisappearingAsync`）
  - 包含导航辅助方法
  - 统一的异常处理和繁忙状态管理

#### 4. 服务层 (Services)
- **数据服务** (Singleton):
  - `DatabaseService` - 数据库初始化和连接管理
  - `CacheService` - 缓存管理

- **核心业务服务** (Transient):
  - `ILearningEngineService` - 学习引擎
  - `IAssessmentService` - 评估服务
  - `IAchievementService` - 成就系统
  - `IProgressTrackingService` - 进度追踪
  - `ILearningPlanService` - 学习计划

- **学科内容服务** (Transient):
  - `IMathContentService` - 数学内容服务
  - `IProblemGeneratorService` - 题目生成器
  - 语文、英语服务（待实现）

#### 5. 仓储层 (Repositories)
- **职责**: 数据访问抽象
- **基类**: `BaseRepository<T>`
- **生命周期**: Scoped
- **已实现仓储**:
  - `IStudentRepository` - 学生数据
  - `ILearningRecordRepository` - 学习记录
  - `IContentRepository` - 内容数据
  - `IAchievementRepository` - 成就数据

---

## 开发规则与规范

### 1. 命名规范

#### 文件命名
- **Models**: 使用实体名称，如 `Student.cs`
- **Views**: 页面名称 + Page，如 `MathLearningPage.xaml`
- **ViewModels**: 页面名称 + ViewModel，如 `MathLearningViewModel.cs`
- **Services**: 接口名 + Service，如 `ILearningEngineService.cs`
- **Repositories**: 实体名 + Repository，如 `StudentRepository.cs`

#### 代码命名
- **类名**: PascalCase（大驼峰）
- **方法名**: PascalCase
- **属性名**: PascalCase
- **私有字段**: _camelCase（下划线开头小驼峰）
- **常量**: UPPER_SNAKE_CASE 或 PascalCase
- **接口**: I开头的PascalCase，如 `IRepository`

### 2. 注释规范

#### XML文档注释
所有公共类、方法、属性必须包含XML文档注释：

```csharp
/// <summary>
/// 类或方法的简要说明
/// </summary>
/// <param name="paramName">参数说明</param>
/// <returns>返回值说明</returns>
```

#### 代码区域
使用 `#region` 组织代码：
- `#region 属性`
- `#region 生命周期方法`
- `#region 命令`
- `#region 辅助方法`

#### 注释分隔符
数据库服务和依赖注入使用分隔符注释：
```csharp
// ========== 数据服务层 (Singleton) ==========
// ========== 核心业务服务层 (Transient) ==========
```

### 3. 依赖注入规范

#### 服务生命周期
在 `MauiProgram.cs` 中注册服务，遵循以下规则：

- **Singleton**:
  - 数据库服务
  - 缓存服务
  - 平台服务（音频、语音识别等）

- **Transient**:
  - 业务逻辑服务
  - 学科内容服务
  - 页面和ViewModel

- **Scoped**:
  - 仓储层

#### 注册顺序
1. 先注册服务 (`RegisterServices`)
2. 再注册仓储 (`RegisterRepositories`)
3. 最后注册视图和ViewModel (`RegisterViewsAndViewModels`)

### 4. 数据库设计规范

#### 表设计
- 使用 `[Table("TableName")]` 指定表名
- 主键使用 `[PrimaryKey, AutoIncrement]`
- 必填字段使用 `[NotNull]`
- 字符串字段指定 `[MaxLength(n)]`
- 不映射字段使用 `[Ignore]`

#### 索引策略
为常用查询字段创建索引：
- 外键字段
- 经常用于WHERE子句的字段
- 用于排序的字段
- 组合查询字段

#### 时间戳字段
每个实体包含：
- `CreatedAt` - 创建时间
- `UpdatedAt` - 更新时间

### 5. ViewModel开发规范

#### 基类继承
所有ViewModel继承 `BaseViewModel`

#### 属性声明
使用MVVM Toolkit的源生成器：
```csharp
[ObservableProperty]
private string _title = string.Empty;
```

#### 命令声明
```csharp
[RelayCommand]
private async Task LoadData()
{
    await ExecuteBusyAsync(async () =>
    {
        // 业务逻辑
    });
}
```

#### 生命周期方法
重写生命周期方法处理页面事件：
- `OnInitializeAsync()` - 初始化逻辑（仅执行一次）
- `OnAppearingAsync()` - 页面显示时
- `OnDisappearingAsync()` - 页面隐藏时

### 6. Repository模式规范

#### 接口定义
继承 `IRepository<T>` 接口：
```csharp
public interface IStudentRepository : IRepository<Student>
{
    // 自定义查询方法
    Task<Student?> GetByNameAsync(string name);
}
```

#### 实现类
继承 `BaseRepository<T>` 并实现接口：
```csharp
public class StudentRepository : BaseRepository<Student>, IStudentRepository
{
    public StudentRepository(DatabaseService databaseService)
        : base(databaseService.GetMainDatabase())
    {
    }
}
```

### 7. 异常处理规范

#### ViewModel异常处理
使用 `ExecuteBusyAsync` 统一处理：
```csharp
await ExecuteBusyAsync(async () =>
{
    // 可能抛出异常的代码
});
```

#### 底层异常
Service和Repository层抛出异常，由ViewModel捕获和处理

#### 用户提示
向用户显示友好的错误消息，技术细节写入日志

### 8. 常量管理

集中在 `Helpers/Constants.cs` 中管理：
- 数据库名称
- 缓存键
- 学科类型
- 难度等级
- 路由名称
- 设置键值

使用嵌套静态类组织：
```csharp
public static class Constants
{
    public static class SubjectTypes
    {
        public const string Math = "Math";
    }
}
```

### 9. 导航规范

#### Shell导航
使用 `AppShell.xaml` 定义路由：
```xml
<ShellContent Route="math" ContentTemplate="{DataTemplate local:MathLearningPage}" />
```

#### ViewModel导航
```csharp
// 简单导航
await NavigateToAsync("math");

// 带参数导航
await NavigateToAsync("math", new Dictionary<string, object>
{
    { "studentId", 1 }
});

// 返回
await GoBackAsync();
```

### 10. 资源管理

#### 文件组织
- 图片: `Resources/Images/`
- 字体: `Resources/Fonts/`
- 音频/视频: `Resources/Raw/`
- 应用图标: `Resources/AppIcon/`
- 启动屏幕: `Resources/Splash/`

#### 全局Usings
在 `GlobalUsings.cs` 中定义常用命名空间

### 11. 平台特定代码

#### 条件编译
```csharp
#if ANDROID
    // Android特定代码
#elif WINDOWS
    // Windows特定代码
#endif
```

#### 平台文件夹
平台特定代码放在 `Platforms/{Platform}/` 目录下

### 12. 数据验证规范

#### 年级范围
1-6年级（小学）

#### 难度等级
- Easy - 简单
- Medium - 中等
- Hard - 困难

#### 学习时长限制
- 最短学习时间: 5分钟
- 最长学习时间: 45分钟
- 推荐学习时间: 25分钟
- 休息时间: 5分钟

---

## 项目特色功能

### 1. 自适应学习引擎
- 根据学生表现动态调整难度
- 个性化学习路径推荐

### 2. 成就与激励系统
- 经验值和等级系统
- 成就徽章
- 积分奖励
- 连续学习天数记录

### 3. 多学科支持
- 语文（汉字、拼音、阅读）
- 数学（计算、概念）
- 英语（词汇、听力、对话）

### 4. 学习计划管理
- 自动生成学习计划
- 任务追踪
- 进度可视化

### 5. 家长监控
- 学习报告
- 进度查看
- 家长控制设置

---

## 开发阶段规划

### 第一阶段：核心架构 ✓
- 数据库架构
- 基础服务层
- MVVM基础架构

### 第二阶段：数学学习模块 ✓
- 数学内容服务
- 计算练习页面
- 题目生成器

### 第三阶段：语文和英语模块
- 语文内容服务
- 英语内容服务
- 对应的UI页面

### 第四阶段：兴趣培养模块
- 科学探索
- 艺术创作
- 编程入门

### 第五阶段：平台服务
- 音频服务
- 语音识别
- 多媒体支持

### 第六阶段：家长中心
- 学习报告
- 数据分析
- 设置管理

---

## 性能优化建议

### 1. 数据库优化
- 合理使用索引
- 批量操作使用事务
- 查询结果分页加载

### 2. UI优化
- 使用虚拟化列表
- 图片懒加载
- 动画性能优化

### 3. 内存管理
- 及时释放资源
- 使用弱引用避免内存泄漏
- 缓存策略合理设置过期时间

### 4. 异步编程
- 避免阻塞UI线程
- 合理使用 `async/await`
- 取消长时间运行的任务

---

## 测试规范

### 单元测试
- Service层逻辑测试
- Repository层数据访问测试
- ViewModel业务逻辑测试

### 集成测试
- 数据库操作测试
- 端到端功能测试

### UI测试
- 页面导航测试
- 用户交互测试

---

## 版本控制建议

### Git提交规范
- `feat:` 新功能
- `fix:` Bug修复
- `docs:` 文档更新
- `style:` 代码格式调整
- `refactor:` 重构
- `test:` 测试相关
- `chore:` 构建/工具相关

### 分支策略
- `main` - 主分支
- `develop` - 开发分支
- `feature/*` - 功能分支
- `bugfix/*` - Bug修复分支

---

## 注意事项

1. **空值处理**: 启用了可空引用类型（Nullable），注意正确使用 `?` 和 `!`
2. **平台差异**: Android和Windows平台特性不同，注意平台特定代码
3. **数据库迁移**: 修改数据模型时考虑数据迁移策略
4. **用户体验**: 针对小学生设计友好、简洁的界面
5. **性能监控**: 关注应用启动时间和响应速度
6. **安全性**: 保护学生隐私数据，遵守相关法规

---

**最后更新**: 2025-11-13
