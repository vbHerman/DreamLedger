---
name: dreamledger-dev
description: 在本仓库（DreamLedger，.NET 8 WPF 梦幻西游记账助手）中修改代码、新增页面或功能、修复构建错误、解释项目结构时使用。
---

# DreamLedger 开发指南

## 项目定位

梦幻西游玩家用的桌面记账工具：记录游戏收益、统计在线时长与点卡消耗、维护物品库。
技术栈：.NET 8 + WPF + MVVM + SQLite + EF Core 8。UI 与注释为中文。

## 固定事实（先看这里，避免走弯路）

- **命名空间不跟随目录**：所有 View 在根命名空间 `DreamLedger`；ViewModel 在 `DreamLedger.ViewModels`；`Services/Data/**` 下的类大多写在 `DreamLedger.Services`。新增文件前先看同目录邻居的 `namespace`。
- **导航是手动 new View**：`MainViewModel` 在命令里 `new XxxView()` 并赋 `DataContext`，不是 DataTemplate 映射，也不走容器解析。
- **存在两份 DI 配置**：真正生效的是 `App.xaml.cs` 构造函数里的 `Host.CreateDefaultBuilder()`；`Services/Data/AppHost.cs` 是未使用的另一份容器，不要照它扩展。
- **数据访问有两种写法，共用同一个库**：
  - EF Core：`AppDbContext` + `RecordRepository` + `RecordService`
  - 原生 SQLite：`Helpers/DatabaseHelper`，连接串统一取自 `DatabaseConfig.ConnectionString`，直接读写 EF 生成的 `Configs` 表
  新增功能优先走 EF；只有无法注入 DbContext 的静态场景才用 `DatabaseHelper`。
- **无 Migrations**：启动时 `Database.EnsureCreatedAsync()` 建库。改了实体/表结构后，删除 `.db` 文件重新运行，不要期待自动迁移。`EnsureCreated` 不会给“已有部分表”的旧库补建缺失表，旧库兼容需自行 `CREATE TABLE IF NOT EXISTS`（`ItemsViewModel` 即此做法）。
- **需要独立 DbContext 时注入 `IDbContextFactory<AppDbContext>`**（容器已同时注册 `AddDbContext` 与 `AddDbContextFactory`），物品库就是此模式；不要在长生命周期对象里持有 scoped `DbContext`。
- **不要调用 `DatabaseHelper.InitializeDatabase()`**：若在 `EnsureCreated` 之前建表，会让 EF 误判数据库已初始化而跳过其余表。正常启动路径不需要它。
- 已引入但基本未使用：`CommunityToolkit.Mvvm`（命令用的是自研 `Helpers/RelayCommand`）、`LiveChartsCore`（图表页仍是占位）。

## 目录职责

| 路径 | 内容 |
| --- | --- |
| `App.xaml(.cs)` | 建 Host、注册服务、EnsureCreated、创建主窗口 |
| `MainWindow.xaml` | 左侧 5 个导航按钮 + 右侧 `ContentControl` 绑定 `CurrentView` |
| `ViewModels/` | `MainViewModel`（导航）、`RecordViewModel`（记账 + 计时器 + 收益计算）、`ItemsViewModel`（物品增删改查 + 名称模糊筛选）、`SummonBeastViewModel`（召唤兽属性增删改）；其余为占位 |
| `Views/` | 6 个 `UserControl`；`RecordView`、`ItemsView`、`SummonBeastView` 已实现，其余为占位文本 |
| `Models/` | `Record`、`Item`、`Character`、`Config`、`GainRecord`、`SummonBeast`（召唤兽名字 + 22 个数值字段） |
| `Services/` | 仓储/账务/统计/物品服务；`StatisticsService`、`ItemService`、`DialogService`、`IconHelper` 是空壳 |
| `Services/Data/DatabaseConfig.cs` | 全项目唯一的 SQLite 连接串常量 |
| `Helpers/` | `RelayCommand`、`DatabaseHelper`、`DatabaseInitializer` |

## 当前构建状态（2026-11-23）

`dotnet build` **通过**（0 error）。已修复的编译问题：

1. `AppDbContext` 补齐 `DbSet<Record> Records`、`DbSet<Item> Items`、`DbSet<Character> Characters`
2. `GainRecord` 增加 `(string itemName, int cashAmount)` 构造，`RecordTime` 默认 `DateTime.Now`

启动已验证：在空目录运行 exe，进程持续存活（被 `timeout` 结束，exit=124），`ledger.db` 自动生成，`Characters/Configs/GainRecords/Items/Records` 五张表与 `PointCardPrice=10000` 种子行均正确。控制台日志里的中文乱码是终端编码问题，库内是正确的 UTF-8。

构建与运行：

```bash
dotnet build -nologo -v q       # 交付前必须 0 error
dotnet run                      # 运行时在进程工作目录生成 ledger.db
```

既有大量 nullable 警告（CS8618/CS8625 等）属历史噪音，不要顺手大范围改；新增代码自己保持可空性正确即可。

## 已知缺陷 / 陷阱

- `RecordView.xaml` 自上而下为：录入区、计时器面板、收益计算 GroupBox、记录列表（`*`）、汇总；新增区块时继续追加 `Grid.Row`，不要复用已有行。
- `App.xaml.cs` 中还有一个从未被调用的私有 `ConfigureServices`，与构造函数内注册重复。
- `MainViewModel` 的 `ShowDashboard/Stats/Settings` 命令只 new 了 View，没有绑定对应 ViewModel，所以这几个页面即使有 VM 也不会生效（`ShowRecord`、`ShowItems`、`ShowSummonBeast` 已正确绑定）。
- `RecordViewModel` 的计时器用 `DispatcherTimer`（UI 线程），每分钟 0.1 点、点卡单价来自数据库；暂停/重置已实现，`CanStart`/`CanPause` 未被命令使用。
- `GetConfigValue` 捕获 `SqliteException` 返回空串，调用方以 10000 兜底——这是有意为之，不要改成抛异常。
- 运行时会在进程工作目录生成 `ledger.db` 及 `-shm`/`-wal` 文件，已在 `.gitignore` 中排除，不要提交。

## 常见任务 → 改哪里

| 任务 | 改动点 |
| --- | --- |
| 新增一个页面 | `Views/XxxView.xaml(.cs)` → `ViewModels/XxxViewModel.cs` → `App.xaml.cs` 注册 VM → `MainViewModel` 加命令 + `MainWindow.xaml` 加按钮 |
| 新增实体/表 | `Models/Xxx.cs` → `AppDbContext` 加 `DbSet` 和约束 → 删库重建 → 需要时补 Repository/Service |
| 调整记账/计时逻辑 | `ViewModels/RecordViewModel.cs` + `Views/RecordView.xaml` |
| 新增配置项 | `AppDbContext.OnModelCreating` 加种子 → `DatabaseHelper.Get/SetConfigValue` 读写（表名 `Configs`） |
| 实现统计页 | `StatisticsService`（空壳）+ `StatsViewModel` + `StatsView.xaml`，数据来自 `IRecordRepository` |
| 全局样式/主题 | `App.xaml` 的 `Application.Resources`（当前为空） |

## 改动约定

1. 动手前先 `dotnet build` 确认基线；改完再 build，汇报要包含错误数。
2. 最小改动：不做无关重构、不升级包、不引入新框架（例如不要为了新页面把导航改成 DataTemplate）。
3. 新增命令沿用 `Helpers/RelayCommand`，新增 VM 沿用现有手写 `INotifyPropertyChanged` 风格，保持一致。
4. 中文注释、中文 UI 文案；源文件保持 UTF-8。
5. 不提交 `bin/`、`obj/`、`*.db`；不主动 `git commit`/`git push`，除非用户明确要求。
