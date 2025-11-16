using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ValorantWIKI.ViewModel;

namespace ValorantWIKI.View
{
    /// <summary>
    /// MapsListPage.xaml 的交互逻辑
    /// </summary>
    public partial class MapsListPage : Page
    {
        private Frame _frame;

        public MapsListPage(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
            this.DataContext = new MapsListViewModel(_frame);
        }
    }
}
