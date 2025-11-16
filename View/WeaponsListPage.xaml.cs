using System.Windows.Controls;
using ValorantWIKI.ViewModel;

namespace ValorantWIKI.View
{
    /// <summary>
    /// WeaponsListPage.xaml 的交互逻辑
    /// </summary>
    public partial class WeaponsListPage : Page
    {
        private Frame _frame;

        public WeaponsListPage(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
            this.DataContext = new WeaponsListViewModel(_frame);
        }
    }
}
