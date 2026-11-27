# 物品多选价格合计

## 背景

物品列表支持名称模糊查询。用户希望勾选多个物品，并分别累加 `Price`、`MerchantPrice`、`CbgPrice`，结果显示在只读文本框；同时提供“全选”开关，再次点击取消全选。

## 方案

- `Item` 增加 `[NotMapped] IsSelected`（仅界面状态，不写入数据库），并实现该属性的变更通知。
- 列表增加复选框列；筛选行增加“全选（当前筛选结果）”复选框。
- `ItemsViewModel` 维护选中数量与三个合计值；单项勾选、全选/取消全选后自动刷新。
- 切换筛选条件时清空勾选，避免隐藏行继续计入合计。
- 保留现有 `SelectedItem` 单选逻辑，修改/删除行为不变。

## 实现步骤

1. `Models/Item.cs`：新增 `IsSelected`（`[NotMapped]`）及 `INotifyPropertyChanged`。
2. `ViewModels/ItemsViewModel.cs`：新增合计属性、全选属性、选中刷新与全选/清空方法。
3. `Views/ItemsView.xaml`：复选框列、全选复选框、合计区域。
4. 构建并用新/旧数据库启动验证。

## 验收标准

- 勾选任意几行，数量与三个合计自动更新。
- 点击“全选”勾选当前筛选结果；再次点击全部取消。
- 输入筛选文字后，勾选与合计清零。
- 修改/删除仍按当前单选行工作。
- `dotnet build` 0 error。
