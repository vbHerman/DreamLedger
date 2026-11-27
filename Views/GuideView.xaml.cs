using DreamLedger.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace DreamLedger
{
    public partial class GuideView : UserControl
    {
        public GuideView()
        {
            InitializeComponent();
        }

        private void GuideTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (DataContext is GuideViewModel vm)
                vm.SelectTreeItem(e.NewValue);
        }
    }
}
