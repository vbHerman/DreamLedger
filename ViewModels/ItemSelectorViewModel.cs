using DreamLedger.Helpers;
using DreamLedger.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DreamLedger.ViewModels
{
    public class ItemCategoryNode
    {
        public string Name { get; set; } = string.Empty;
    }

    public class ItemSelectorViewModel : INotifyPropertyChanged
    {
        private readonly List<Item> _allItems = new List<Item>();

        public ObservableCollection<ItemCategoryNode> Categories { get; } = new ObservableCollection<ItemCategoryNode>();
        public ObservableCollection<Item> FilteredItems { get; } = new ObservableCollection<Item>();
        public ObservableCollection<Item> RecentItems { get; } = new ObservableCollection<Item>();
        public ObservableCollection<Item> FavoriteItems { get; } = new ObservableCollection<Item>();

        private ItemCategoryNode? _selectedCategoryNode;
        public ItemCategoryNode? SelectedCategoryNode
        {
            get => _selectedCategoryNode;
            set
            {
                _selectedCategoryNode = value;
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value ?? string.Empty;
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        private Item? _selectedItem;
        public Item? SelectedItem
        {
            get => _selectedItem;
            set { _selectedItem = value; OnPropertyChanged(); }
        }

        public ICommand SelectItemCommand { get; }
        public ICommand ToggleFavoriteCommand { get; }

        public ItemSelectorViewModel(IEnumerable<Item> items)
        {
            _allItems.AddRange(items);

            SelectItemCommand = new RelayCommand(SelectItem);
            ToggleFavoriteCommand = new RelayCommand(ToggleFavorite);

            BuildCategories();
            ApplyFilter();
        }

        private void BuildCategories()
        {
            Categories.Clear();
            Categories.Add(new ItemCategoryNode { Name = "全部" });
            Categories.Add(new ItemCategoryNode { Name = "宝石" });
            Categories.Add(new ItemCategoryNode { Name = "强化石" });
            Categories.Add(new ItemCategoryNode { Name = "魔兽要诀" });
            Categories.Add(new ItemCategoryNode { Name = "未分类" });

            SelectedCategoryNode = Categories[0];
        }

        private static string GetCategory(Item item)
        {
            var name = item.Name ?? string.Empty;
            if (name.Contains("要诀")) return "魔兽要诀";
            if (name.Contains("强化石")) return "强化石";
            if (name.Contains("宝石") || name.Contains("玛瑙") || name.Contains("舍利") || name.Contains("石"))
                return "宝石";

            return "未分类";
        }

        private void ApplyFilter()
        {
            var selectedCategory = SelectedCategoryNode?.Name ?? "全部";

            var list = _allItems.Where(i => PinyinHelper.Matches(i.Name, SearchText));
            if (selectedCategory != "全部")
                list = list.Where(i => GetCategory(i) == selectedCategory);

            FilteredItems.Clear();
            foreach (var item in list)
                FilteredItems.Add(item);
        }

        private void SelectItem(object? parameter)
        {
            if (parameter is not Item item) return;

            SelectedItem = item;

            var existing = RecentItems.FirstOrDefault(i => i.Id == item.Id);
            if (existing != null) RecentItems.Remove(existing);
            RecentItems.Insert(0, item);
            while (RecentItems.Count > 8)
                RecentItems.RemoveAt(RecentItems.Count - 1);
        }

        private void ToggleFavorite(object? parameter)
        {
            if (parameter is not Item item) return;

            var existing = FavoriteItems.FirstOrDefault(i => i.Id == item.Id);
            if (existing != null)
                FavoriteItems.Remove(existing);
            else
                FavoriteItems.Add(item);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
