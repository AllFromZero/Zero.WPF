using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Zero.WPF.Models;

namespace Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void wbtn_2_Click(object sender, RoutedEventArgs e)
        {
            txt_light1.Visibility = wbtn_2.IsOn == true ? Visibility.Collapsed : Visibility.Visible;
        }

        private void ZeroMarkPanel_MarkCreated(object? sender, MarkItem e)
        {
            if (DataContext is MainWindowVM vm)
            {
                vm.MarkPanelTestVM.OnMarkCreated(e);
            }
        }
    }
}