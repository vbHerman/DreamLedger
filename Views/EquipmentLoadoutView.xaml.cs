using DreamLedger.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DreamLedger
{
    public partial class EquipmentLoadoutView : UserControl
    {
        public EquipmentLoadoutView()
        {
            InitializeComponent();

            // 不用 XAML 的 EventSetter：WPF 解析 EventSetter 时会往 %TEMP%\WPF 写临时文件，
            // 在受限环境下会抛 UnauthorizedAccessException。改为 Loaded 后纯代码挂事件。
            Loaded += (_, _) => AttachNumericHandlers(this);
        }

        /// <summary>
        /// 遍历可视化树，给带 Tag="NumericField" 的输入框挂上「点击清空 0」事件。
        /// 方案名称框与只读汇总框没有这个 Tag，不受影响。
        /// </summary>
        private static void AttachNumericHandlers(DependencyObject root)
        {
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);

                if (child is TextBox textBox && !textBox.IsReadOnly &&
                    textBox.Tag as string == "NumericField")
                {
                    textBox.GotFocus -= FieldInput_GotFocus;
                    textBox.GotFocus += FieldInput_GotFocus;
                    textBox.LostFocus -= FieldInput_LostFocus;
                    textBox.LostFocus += FieldInput_LostFocus;
                }

                AttachNumericHandlers(child);
            }
        }

        private void Form_LostFocus(object sender, RoutedEventArgs e)
        {
            if (DataContext is EquipmentLoadoutViewModel vm)
                vm.RefreshSummary();
        }

        /// <summary>
        /// 数值输入框获得焦点时，若当前值为 0（默认值）则清空，方便直接输入新值。
        /// </summary>
        private static void FieldInput_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox && !textBox.IsReadOnly &&
                double.TryParse(textBox.Text.Trim(), out var value) && value == 0)
            {
                textBox.Text = string.Empty;
                textBox.CaretIndex = 0;
            }
        }

        /// <summary>
        /// 清空后未输入直接离开时恢复为 0：实体字段是 double（非 nullable），
        /// 空字符串无法回写绑定源，恢复 0 保持界面与数据一致。
        /// </summary>
        private static void FieldInput_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox && !textBox.IsReadOnly &&
                string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = "0";
            }
        }
    }
}
