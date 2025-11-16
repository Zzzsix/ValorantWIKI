using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Controls;

namespace ValorantWIKI.ViewModel
{
    public partial class MainViewModel : ObservableObject
    {
        private Frame _mainFrame;

        public MainViewModel(Frame mainFrame)
        {
            _mainFrame = mainFrame;
        }

        [RelayCommand]
        private void ShowWeaponList()
        {
            _mainFrame.Navigate(new View.WeaponsListPage(_mainFrame));
        }

        [RelayCommand]
        private void ShowAgentsList()
        {
            // 后续实现角色页面
            _mainFrame.Navigate(new View.AgentsListPage(_mainFrame));
        }

        [RelayCommand]
        private void ShowMapsList()
        {
            // 后续实现地图页面
            _mainFrame.Navigate(new View.MapsListPage(_mainFrame));
        }
    }
}
