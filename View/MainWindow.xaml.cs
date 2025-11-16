using System.Windows;
using ValorantWIKI.View;
using ValorantWIKI.ViewModel;

namespace ValorantWIKI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // 设置主窗口的 DataContext
            this.DataContext = new MainViewModel(MainFrame);

            //设置启动默认界面
            MainFrame.Navigate(new WeaponsListPage(MainFrame));
        }
    }
}