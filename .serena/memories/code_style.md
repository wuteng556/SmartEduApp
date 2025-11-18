# 代码风格和约定

## C# 编码规范

### 命名约定
- **类名**: PascalCase (例如: `StudentRepository`, `LearningEngineService`)
- **接口**: 以 `I` 开头 + PascalCase (例如: `IRepository`, `ILearningEngineService`)
- **方法**: PascalCase (例如: `GetStudentById`, `CalculateScore`)
- **属性**: PascalCase (例如: `StudentId`, `IsActive`)
- **私有字段**: camelCase 或 _camelCase (例如: `_database`, `studentId`)
- **参数**: camelCase (例如: `studentId`, `contentType`)
- **常量**: PascalCase (例如: `MaxRetries`, `DefaultTimeout`)
- **枚举**: PascalCase (例如: `DifficultyLevel`, `ContentType`)

### 代码组织
- 使用 `namespace` 组织代码，遵循目录结构
- 一个文件一个类（除非是嵌套类）
- 使用 `partial` 关键字配合 MVVM Source Generators

### MVVM 模式
- 所有 ViewModel 继承自 `BaseViewModel`
- 使用 `[ObservableProperty]` 特性自动生成属性
- 使用 `[RelayCommand]` 特性自动生成命令
- ViewModel 不直接访问数据库，通过 Service 和 Repository 层

### 异步编程
- 异步方法以 `Async` 结尾 (例如: `GetStudentAsync`)
- 使用 `async/await` 模式
- 避免 `async void`，除非是事件处理程序

### 可空性
- 项目启用了 Nullable 引用类型
- 使用 `?` 标记可空类型
- 使用 `!` 仅在确定不为 null 时

### 注释和文档
- 公共 API 使用 XML 文档注释 (`///`)
- 复杂逻辑添加行内注释说明
- 使用有意义的变量和方法名，减少不必要的注释

## SQLite 规范
- 表名使用复数形式 (例如: `Students`, `LearningRecords`)
- 主键命名为 `Id`
- 外键使用 `表名单数 + Id` (例如: `StudentId`)
- 使用 SQLite 特性标注实体类：`[Table]`, `[PrimaryKey]`, `[NotNull]`, `[Ignore]`

## XAML 规范
- 使用 `x:Name` 为需要引用的控件命名
- 使用 `x:DataType` 启用编译时绑定检查
- 资源定义在 `Resources/Styles/` 目录
- 自定义控件放在 `Controls/` 目录

## 文件组织
- 相关文件放在同一目录
- ViewModel 和 View 使用相同的基础名称
- 服务接口和实现放在同一目录
