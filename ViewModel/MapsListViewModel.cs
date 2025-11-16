using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using ValorantWIKI.Server;
using ValorantWIKI.Model;
using ValorantWIKI.View;

namespace ValorantWIKI.ViewModel
{
    public partial class MapsListViewModel : ObservableObject
    {
        // 自动属性（通知 UI）
        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string statusMessage = "正在加载武器数据...";

        // 自动通知的集合（UI 自动更新）
        public ObservableCollection<Maps> Maps { get; } = new();


        //分页导航用的 Frame
        private Frame _frame;
        public MapsListViewModel(Frame frame)
        {
            _frame = frame;
            LoadMapsCommand.Execute(null);
        }

        //显示武器列表
        [RelayCommand]
        private void ShowMapsList()
        {
            _frame.Navigate(new MapsListPage(_frame));
        }


        // 自动生成 IRelayCommand（不用自己写 ICommand）
        [RelayCommand]
        private async Task LoadMaps()
        {
            IsLoading = true;
            StatusMessage = "正在从服务器获取武器信息...";

            var data = new Dictionary<string, string>
            {
                { "language", "zh-CN" }
            };

            string api = API.CreateGetURL("/v1/maps", data);

            try
            {
                var json = await API.httpGet(api);
                Maps.Clear();

                foreach (var node in json["data"])
                {
                    string name = node["displayName"]?.ToString() ?? node["name"]?.ToString() ?? "未知";

                    string icon = node["splash"]?.ToString() ?? "";

                    Maps maps = new()
                    {
                        DisplayName = name,
                        Splash = icon
                    };

                    Maps.Add(maps);
                }

                StatusMessage = $"武器加载完成（共 {Maps.Count} 项）";
            }
            catch
            {
                StatusMessage = "加载失败，请检查网络！";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
