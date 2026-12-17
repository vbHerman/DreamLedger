---
name: dreamledger-dev
description: 在本仓库（DreamLedger，.NET 8 WPF 梦幻西游记账助手）中修改代码、新增页面或功能、修复构建错误、解释项目结构时使用。覆盖记账/计时、物品库（含人民币与梦幻币换算、多选合计、拼音选择器）、召唤兽、角色配装模拟器、游戏攻略、设置页。
---

# DreamLedger 开发指南

> 本指南基于 2026-11-27 对当前工作区的全量复核重写。只写"现在真的如此"的事实；历史描述与新现状冲突处以本文件为准。

## 项目定位

梦幻西游玩家用的桌面记账工具：记录游戏收益、统计在线时长与点卡消耗、维护物品库，并附带召唤兽/配装模拟与攻略管理。
技术栈：.NET 8 + WPF + MVVM + SQLite + EF Core 8。UI 与注释均为中文。
主窗口左侧 6 个导航按钮（记账 / 物品库 / 召唤兽 / 角色配装模拟器 / 游戏攻略 / 设置），右侧 `ContentControl` 承载 `CurrentView`。6 个页面均已实现；统计页与仪表盘页均已移除，人民币(元)与梦幻币(万)换算已并入物品库页。

## 固定事实（先看这里，避免走弯路）

- **命名空间只部分跟随目录，新增文件先看同目录邻居**：
  - `Models/**` → `DreamLedger.Models`；`ViewModels/**` → `DreamLedger.ViewModels`；`Services/**`（顶层）→ `DreamLedger.Services`；`Helpers/**` → `DreamLedger.Helpers`（**例外：`RelayCommand.cs` 在 Helpers 目录但写在 `DreamLedger`**）。
  - 所有 View 的 code-behind 与 XAML `x:Class` 都是 `DreamLedger.XxxView`，不是 `DreamLedger.Views`。
  - `Services/Data/**` → `DreamLedger.Services.Data`（`AppDbContext`/`AppHost`/`DatabaseConfig`）；`Services/Data/Repositories/**` → `DreamLedger.Services.Data.Repositories`；**但 `Services/Data/Accounting/**` 两个文件写在 `DreamLedger.Services`**。
- **导航是手动 new View，不是 DataTemplate，也不走容器解析**：`MainViewModel` 的命令里 `new XxxView()` 并赋 `DataContext`。6 个命令 `ShowRecord/ShowItems/ShowSummonBeast/ShowEquipmentLoadout/ShowGuide/ShowSettings` 均已绑定对应子 VM；统计页与 `ShowStatsCommand`、仪表盘页与 `ShowDashboardCommand` 均已删除。构造函数末尾执行 `ShowRecordCommand.Execute(null)`，启动即记账页。`MainWindow` 的 DataContext 由 `App.OnStartup` 注入（`MainWindow.xaml.cs:22` 的赋值是注释）。
- **存在三份 DI 配置，只有一份生效**：真正生效的是 `App.xaml.cs` 构造函数里的 `Host.CreateDefaultBuilder()`（L18–46）；`Services/Data/AppHost.cs` 是零调用的另一份容器（只注册 DbContext + MainViewModel(Singleton) + RecordViewModel）；`App.xaml.cs:78–91` 的私有 `ConfigureServices` 也是零调用的重复死代码。注意 `App.AppHost`（IHost 属性）会遮蔽同名静态类 `DreamLedger.Services.Data.AppHost`。
- **数据访问现实**：所有业务 ViewModel 注入 `IDbContextFactory<AppDbContext>`（不要在长生命周期对象里持有 scoped DbContext）；`AppDbContext` 同时以 `AddDbContext` 与 `AddDbContextFactory` 注册。`IRecordRepository`/`RecordRepository` 有真实 EF CRUD、`RecordService` 有真实逻辑，构成闭环但**没有任何消费方**；`IAccountingService/AccountingService`、`StatisticsService`、`ItemService`、`DialogService` 都是空壳。配置（Configs 表）读写仍走静态 `Helpers/DatabaseHelper`。
- **无 Migrations**：启动时 `dbContext.Database.EnsureCreatedAsync()` 建库（`App.xaml.cs:60`）。改了实体/表结构后删 `.db` 文件重新运行，不要期待自动迁移；`EnsureCreated` 不会给"已有部分表/列"的旧库补建缺失表列。当前事实标准是在各 ViewModel 里写 `EnsureTable`：`CREATE TABLE IF NOT EXISTS` + `PRAGMA table_info` + `ALTER TABLE ADD COLUMN`（必要时重命名旧列），共 5 处（DatabaseHelper 的 Configs 补表 + Items/SummonBeast/EquipmentLoadout/Guide）。这些 DDL 是"仅旧库补表/列"的合法例外，可用原生 `SqliteConnection`/`ExecuteSqlRaw`，并注明原因。
- **不要在 `EnsureCreated` 之前调用 `DatabaseHelper.InitializeDatabase()`**：提前建表会让 EF 误判数据库已初始化而跳过其余表。`SettingsViewModel` 构造时（Host 已启动、EnsureCreated 已完成）调用它仅为兼容缺少 `Configs` 的旧库，不要移到 App 启动阶段。
- **已引入但源码中完全未使用的包**：`CommunityToolkit.Mvvm`（8.2.2）与 `LiveChartsCore.SkiaSharpView.WPF`（2.0.0-rc2）。命令一律用自研 `Helpers/RelayCommand`（`CanExecuteChanged` 挂 `CommandManager.RequerySuggested`，无 `RaiseCanExecuteChanged`），ViewModel 一律手写 `INotifyPropertyChanged`。
- **连接串唯一源头**：`Services/Data/DatabaseConfig.cs:6` 的 `"Data Source=ledger.db"`，在进程工作目录生成库文件。
- **点卡单价种子 1.43 有两处维护**：`AppDbContext.OnModelCreating` 的 `HasData` 与 `DatabaseHelper.InitializeDatabase` 的补种子，改默认值时两处都要改；`RecordViewModel.LoadPointCardPrice` 读取失败兜底也是 1.43。
- **人民币/梦幻币兑换比例是全局共享配置**：`Helpers/ExchangeRateStore.cs` 静态持有 `RmbRatio`/`CoinRatioWan`，持久化到 Configs 表的 `ExchangeRatioRmb`（默认 210）与 `ExchangeRatioCoinWan`（默认 3000）。`App.OnStartup` 在 `EnsureCreatedAsync` 之后调用 `ExchangeRateStore.Load()`；记账页 `RecordViewModel.RatioRmb/RatioCoinWan` 与物品库页 `ItemsViewModel.RmbRatioText/CoinRatioText` 都读写它，任一处修改即写库并通过 `ExchangeRateStore.Changed` 事件通知另一处刷新。改默认值需同步 `ExchangeRateStore.DefaultRmb/DefaultCoinWan`、`AppDbContext` 的 `HasData`、`DatabaseHelper` 的补种子三处。

## 目录职责

| 路径 | 内容 |
| --- | --- |
| `App.xaml(.cs)` | 建 Host、注册服务/VM、EnsureCreated、创建主窗口；`StartupUri` 被注释；`OnExit` 停止并释放 Host |
| `MainWindow.xaml(.cs)` | 左侧 6 个导航按钮 + 右侧 `ContentControl` 绑定 `CurrentView` |
| `ViewModels/` | `MainViewModel`（导航）、`RecordViewModel`（物品选择弹窗 + 计时器 + 两套收益计算 + 内存记录列表）、`ItemsViewModel`（物品增删改查 + 名称模糊筛选 + 勾选合计 + 人民币/梦幻币换算）、`ItemSelectorViewModel`（汉字/拼音/首字母搜索 + 收藏 + 最近使用）、`SummonBeastViewModel`、`EquipmentLoadoutViewModel`、`GuideViewModel`、`SettingsViewModel`（Configs 通用增删改查） |
| `Views/` | 7 个 XAML：`RecordView`、`ItemsView`、`ItemSelectorView`（唯一 `Window`，其余为 `UserControl`）、`SummonBeastView`、`EquipmentLoadoutView`、`GuideView`、`SettingsView` 全部实现；统计页 `StatsView` 与仪表盘页 `DashboardView` 均已删除 |
| `Models/` | `Record`、`Item`、`Character`、`Config`、`GainRecord`、`SummonBeast`（名字 + 22 个可空数值字段）、`EquipmentLoadout`（人物基础属性 + 12 组装备属性 + 价格 + 种族 + NotMapped 汇总）、`Guide`（标题/分类/难度/纯文本正文/图片路径/更新时间）；`GuideCategoryNode` 是只用于 TreeView 的不入库模型 |
| `Services/` | `RecordService`（真实但无人调用）；`StatisticsService`、`ItemService`、`DialogService` 空壳；`Data/Repositories` 有 EF CRUD 仓储；`Data/Accounting` 两个文件（namespace `DreamLedger.Services`）是空壳 |
| `Helpers/` | `RelayCommand`（namespace `DreamLedger`）、`DatabaseHelper`（静态 EF Core 封装）、`DatabaseInitializer`（实现完整但零调用）、`PinyinHelper`（内置约 90 字映射，汉字/全拼/首字母三路匹配）、`IconHelper`（空壳） |
| `Services/Data/DatabaseConfig.cs` | 全项目唯一的 SQLite 连接串常量 |

## 当前构建状态（2026-11-27 复核）

- 上一次有明确记录的构建为 **2026-11-23：0 error**；既有大量 nullable 警告（CS8618/CS8625 等）属历史噪音，不要顺手大范围改，新增代码自己保持可空性正确即可。
- 本次在 DSH 沙箱中 `dotnet build` **未能完成验证**，失败全部是环境原因而非 C# 编译错误：NuGet 源不可达（NU1900）、Roslyn/MSBuild 需要命名管道 `\\.\pipe\LOCAL\dotnet_*` 被沙箱拒绝（MSB3883）、提权重试时 `%TEMP%` 不可写（MSB1025）。因此**不能声称当前代码 0 error**；本次合并换算到物品库页、删除统计页与仪表盘页后同样未能验证，在普通终端上交付前仍必须执行 `dotnet build -nologo -v q` 并确认 0 error。

```bash
dotnet build -nologo -v q       # 交付前必须 0 error
dotnet run                      # 运行时在进程工作目录生成 ledger.db
```

## 已知缺陷 / 陷阱

- **`RecordView` 自上而下 5 行**：录入区（`WrapPanel`：只读名称 + 「选择」按钮 + 「记录商人价」+ 金额 + 「保存金额」）、计时器面板、收益计算 GroupBox、记录列表（`*`）、底部净收益汇总。新增区块时继续追加 `Grid.Row`，不要复用已有行。
- **记账有"两套并行计算"，页面出现两个不同的净收益**：① 计时器用 `PointCardPrice`（1.43 两）+ 1/5 倍率 → `TotalCashConsumed`，暂停固化 `_settledCashConsumed`，底部 `NetGain = TotalGain - 结算消耗`（可为负）；② 收益计算 GroupBox 用 `PointsPerHour=6` / `RmbPerPoint=0.1` / `AccountCount=5` / 比例 → `TotalPoints`/`PointCardRmb`/`IncomeRmb`/`NetRmb`。**`NetGain ≠ NetRmb`**，改公式前先确认改的是哪一套。开始/暂停时把当前 `HH:mm` 写入 `StartTimeText`/`EndTimeText`，而这两个属性又是第二套 `OnlineHours` 的输入，存在隐蔽耦合；再次「开始」会覆盖 `StartTimeText`。
- **计时器细节**：`DispatcherTimer` 1 秒；每分钟 0.1 点（`0.1/60` 每秒）；「开始」写 `StartTimeText`，「暂停」写 `EndTimeText` 并固化结算消耗；「重置」清零结算值；倍率按钮 1↔5。`CanStart`/`CanPause` 定义了但命令未使用，按钮始终可用，靠 `_isRunning` 守卫吞掉重复点击。
- **收益计算 GroupBox 第 5 列有 5 个临时输入框** `ExtraIncome1Text`～`ExtraIncome5Text`，不持久化；任一框变化即求和写入 `CoinIncomeWan`（`double?`）。但 `CoinIncomeWan` 同时绑可编辑 TextBox，手输后再动 Extra 会被覆盖。`StartTimeText`/`EndTimeText`/`CoinIncomeWan` 首次启动为空，`IncomeRmb` 用 `CoinIncomeWan ?? 0`。
- **记录只存内存**：`AddGainRecord` 只 `GainRecords.Add`，不写数据库；`GainRecords` DbSet 与 `RecordService`/`IRecordRepository` 存在且注册但 `RecordViewModel` 完全没用，重启即丢。`GainRecord` 的带参构造是 `(string itemName, double cashAmount)`，单位万两。
- **点卡单价运行时更新不生效**：`LoadPointCardPrice` 只在构造时读一次，`SavePointCardPrice` 全项目无调用者；设置页改 Configs 里的值不会刷新运行中的 `RecordViewModel`（需重启）。`DatabaseHelper.GetConfigValue` 捕获 `SqliteException` 返回空串是有意为之（`RecordViewModel` 兜底 1.43），不要改成抛异常；`SetConfigValue` 不捕获异常。
- **`ItemSelectorView` 是独立弹窗**（汉字/拼音/首字母搜索 + 分类 TreeView + 物品网格 + 最近使用/收藏），确认后回填 `RecordView` 只读框；`PinyinHelper.Matches` 走原文/全拼/首字母三路，映射内置、不依赖第三方包。收藏 `ToggleButton` 未绑 `IsChecked`，收藏/最近使用不持久化；`AvailableItems` 是构造时快照，`RecordViewModel.LoadItems` 只在构造时调用，物品库新增/删除后需重启程序选择器才会更新；选中物品后仍需点「确认」关闭。
- **物品库多选合计已实现**：`Item.IsSelected`（`[NotMapped]` + 变更通知）+ 复选框列 + 「全选（当前筛选结果）」（再次点击取消）+ 数量与 `Price`/`MerchantPrice`/`CbgPrice` 三个合计只读框；切换筛选文字会清空勾选，避免隐藏行计入合计。修改/删除仍按 `SelectedItem` 单选行工作，两套选择逻辑互不干扰。
- **`SummonBeast` 数值字段全为 nullable**，输入框允许留空；默认值：等级 180、护腕 100、项圈伤害 50、项圈速度 68、铠甲伤害 50、迅捷 44、矫健 18、坐骑统御伤害/速度各 12，其余为空。保存前 `NormalizeNullsToZero()` 把空值按 0 入库；「清空」恢复默认值。「计算」调 `Current.CalculateStats()`，并靠 `OnPropertyChanged(nameof(Current))` 刷新界面（实体本身不实现 INPC）。旧库列名 `NecklaceParam1/2`、`ArmorParam1/2`、`MountParam1/2` 会重命名为 `Damage/Speed` 等。
- **`EquipmentLoadout` 表单很大**：13 个 GroupBox（人物基础 + 头盔/腰带/鞋子/衣服/武器/项链 + 耳饰/戒子/配饰/手镯/阳魄/阴魄），全 double 字段；汇总属性是 `[NotMapped]`：`TotalPrice`、`TotalSpeed`、`TotalDefense`、`WeaponMagicDamage`、`WeaponTotalDamage`、`StrengthToDamageRatio`（人族 0.67 / 魔族 0.77 / 仙族 0.57）。「刷新汇总」由 `LostFocus` 或按钮触发，未失焦时可能显示旧值；实体本身不实现 INPC。数值输入框统一用 `FieldInput` 样式（`Tag="NumericField"`），`Loaded` 时由 `AttachNumericHandlers` 遍历可视化树挂 `GotFocus`/`LostFocus`：获得焦点时若值为 0 自动清空，失焦留空恢复 0，方案名称与只读汇总框不受影响。**不要用 XAML `EventSetter` 实现**——WPF 解析 `EventSetter` 会往 `%TEMP%\WPF` 写 `.bvk` 临时文件，受限环境会抛 `UnauthorizedAccessException`。
- **`GuideView`** 左右两列 + `GridSplitter`；左 `TreeView` 按副本/活动/技巧/神器攻略四类分组（`GuideViewModel.CategoryOptions`），搜索框实时过滤标题或正文；正文用多行 `TextBox`（纯文本/Markdown）而非 RichTextBox，避免 FlowDocument 序列化；图片只保存选择的本地路径并预览。`BuildTree` 只遍历 `CategoryOptions` 里的分类，其他分类的攻略不会显示；左侧「删除当前」与右侧「删除攻略」两个按钮都绑 `DeleteCommand`，行为重复。
- **`SettingsView`** 是 Configs 表通用增删改查（Key/Value/Description），不再是点卡单价专有输入/兜底；`SettingsView.xaml:19–27` 描述输入嵌套 StackPanel + 残留注释块，布局冗余但无害。
- **死代码别误删**：`Services/Data/AppHost.cs`、`Helpers/DatabaseInitializer.cs`（含"金柳露"示例物品种子）、`App.xaml.cs:78–91` 的 `ConfigureServices`、空的 `IconHelper` 都是零调用遗留，除非用户明确要求，不要顺手重构。
- 运行时会在进程工作目录生成 `ledger.db` 及 `-shm`/`-wal` 文件，已在 `.gitignore` 中排除；`bin/`、`obj/` 同样不要提交。

## 常见任务 → 改哪里

| 任务 | 改动点 |
| --- | --- |
| 新增一个页面 | `Views/XxxView.xaml(.cs)` → `ViewModels/XxxViewModel.cs` → `App.xaml.cs` 有效构造函数里注册 VM → `MainViewModel` 加命令并 **给 View 绑定 DataContext** → `MainWindow.xaml` 加按钮。不要改成 DataTemplate 导航。 |
| 调整人民币/梦幻币换算 | 比例是共享配置：改 `Helpers/ExchangeRateStore.cs`（键名/默认值/读写逻辑）。物品库页 UI 在 `Views/ItemsView.xaml` 的换算 `Expander`（可折叠，默认展开），属性在 `ViewModels/ItemsViewModel.cs`（`RmbRatioText`/`CoinRatioText`/`DreamCoinInputText`/`RmbFromCoinText`/`RmbInputText`/`CoinFromRmbText` 与 `RecalculateRmb`/`RecalculateCoin`）；**双向**换算，结果保留两位小数。记账页通过 `RecordViewModel.RatioRmb/RatioCoinWan` 读写同一份值。 |
| 新增实体/表 | `Models/Xxx.cs` → `AppDbContext` 加 `DbSet` 和约束 → 删库重建 → 必须补 `EnsureTable`（旧库兼容 DDL），需要时补仓储/服务。 |
| 调整记账/计时/收益计算 | `ViewModels/RecordViewModel.cs` + `Views/RecordView.xaml`；注意上文"两套并行计算"与共用时间字段的耦合。 |
| 调整物品库/多选合计 | `Models/Item.cs`、`ViewModels/ItemsViewModel.cs`、`Views/ItemsView.xaml`；保留 `SelectedItem` 单选编辑/删除逻辑。 |
| 调整物品选择器搜索/收藏 | `ViewModels/ItemSelectorViewModel.cs`、`Helpers/PinyinHelper.cs`、`Views/ItemSelectorView.xaml(.cs)`。 |
| 召唤兽 / 配装 / 攻略 | 对应 `Models/` + `ViewModels/` + `Views/` 三件套；改公式看 `SummonBeast.CalculateStats()` / `EquipmentLoadout` 的 NotMapped 汇总属性。 |
| 新增配置项 | `AppDbContext.OnModelCreating` 加 `HasData` → `DatabaseHelper.Get/SetConfigValue` 读写（表名 `Configs`）→ 需要时在 `SettingsView` 显示。 |
| 修改点卡单价 | 同时改 `AppDbContext.cs:30–32`、`Helpers/DatabaseHelper.cs:32–41`、`RecordViewModel.cs:218` 三处，并注意运行时不刷新。 |

## 改动约定

1. 动手前先 `dotnet build` 确认基线；改完再 build，汇报要包含错误数。本沙箱内 build 因命名管道受限时如实说明，不要伪报 0 error。
2. 最小改动：不做无关重构、不升级包、不引入新框架（例如不要为了新页面把导航改成 DataTemplate）；不顺手清理上述死代码。
3. 新增命令沿用 `Helpers/RelayCommand`，新增 VM 沿用现有手写 `INotifyPropertyChanged` 风格，保持一致。
4. 中文注释、中文 UI 文案；源文件保持 UTF-8。
5. 不提交 `bin/`、`obj/`、`*.db`；不主动 `git commit`/`git push`，除非用户明确要求。
6. 业务增删改查统一用 EF Core 写法（`DbSet` + LINQ + `SaveChanges`/`SaveChangesAsync`）；仅旧库补表/列 DDL 例外，可用原生 `SqliteConnection`/`ExecuteSqlRaw("CREATE TABLE IF NOT EXISTS ...")` 并注明原因。
