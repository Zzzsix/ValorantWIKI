using System.Windows.Controls;

namespace ValorantWIKI.View
{
    /// <summary>
    /// WeaponsDetailPage.xaml 的交互逻辑
    /// </summary>
    public partial class WeaponDetailPage : Page
    {
        private Frame _frame;

        public WeaponDetailPage(Frame frame,string id)
        {
            InitializeComponent();
            _frame = frame;
            var viewModel = new ViewModel.WeaponDetailViewModel(id);
            this.DataContext = viewModel;

            // 调用加载命令
            viewModel.LoadWeaponDetailCommand.Execute(null);
        }
    }
}
