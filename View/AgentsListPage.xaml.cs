using System.Windows.Controls;
using ValorantWIKI.ViewModel;

namespace ValorantWIKI.View
{
    /// <summary>
    /// AgentsListPage.xaml 的交互逻辑
    /// </summary>
    public partial class AgentsListPage : Page
    {
        private Frame _frame;

        public AgentsListPage(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
            this.DataContext = new AgentsListViewModel(_frame);
        }
    }
}
