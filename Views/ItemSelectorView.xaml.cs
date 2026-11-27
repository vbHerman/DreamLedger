using DreamLedger.Models;
using DreamLedger.ViewModels;
using System.Windows;

namespace DreamLedger
{
    public partial class ItemSelectorView : Window
    {
        public ItemSelectorView(IEnumerable<Item> items)
        {
            InitializeComponent();
            DataContext = new ItemSelectorViewModel(items);
        }

        public Item? SelectedItem => (DataContext as ItemSelectorViewModel)?.SelectedItem;

        private void SelectorTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (DataContext is ItemSelectorViewModel vm)
                vm.SelectedCategoryNode = e.NewValue as ItemCategoryNode;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedItem != null)
                DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
