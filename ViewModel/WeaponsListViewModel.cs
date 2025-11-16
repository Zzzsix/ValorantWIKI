using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using ValorantWIKI.Server;
using ValorantWIKI.Model;
using ValorantWIKI.View;

namespace ValorantWIKI.ViewModel
{
    public partial class WeaponsListViewModel : ObservableObject
    {
        // 自动属性（通知 UI）
        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string statusMessage = "正在加载武器数据...";

        // 自动通知的集合（UI 自动更新）
        public ObservableCollection<Weapons> Weapons { get; } = new();


        //分页导航用的 Frame
        private Frame _frame;

        public WeaponsListViewModel(Frame frame)
        {
            _frame = frame;
            LoadWeaponsCommand.Execute(null);
        }

        //显示武器列表
        [RelayCommand]
        private void ShowWeaponList()
        {
            _frame.Navigate(new WeaponsListPage(_frame));
        }

        //显示武器详情页
        [RelayCommand]
        private void ShowWeaponDetail(string id)
        {
            _frame.Navigate(new WeaponDetailPage(_frame, id));
        }


        // 自动生成 IRelayCommand（不用自己写 ICommand）
        [RelayCommand]
        private async Task LoadWeapons()
        {
            IsLoading = true;
            StatusMessage = "正在从服务器获取武器信息...";

            var data = new Dictionary<string, string>
            {
                { "language", "zh-CN" }
            };

            string api = API.CreateGetURL("/v1/weapons", data);

            try
            {
                var json = await API.httpGet(api);
                Weapons.Clear();

                foreach (var node in json["data"])
                {
                    string id = node["uuid"]?.ToString() ?? "";

                    string name = node["displayName"]?.ToString() ?? node["name"]?.ToString() ?? "未知";

                    string icon = node["displayIcon"]?.ToString() ?? "";

                    Weapons weapon = new()
                    {
                        Id = id,
                        Name = name,
                        DisplayIcon = icon
                    };

                    Weapons.Add(weapon);
                }

                StatusMessage = $"武器加载完成（共 {Weapons.Count} 项）";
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
