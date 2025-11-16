using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using ValorantWIKI.Model;
using ValorantWIKI.Server;
using ValorantWIKI.View;

namespace ValorantWIKI.ViewModel
{
    public partial class AgentsListViewModel : ObservableObject
    {
        // 自动属性（通知 UI）
        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string statusMessage = "正在加载武器数据...";

        // 自动通知的集合（UI 自动更新）
        public ObservableCollection<Agents> Agents { get; } = new();


        //分页导航用的 Frame
        private Frame _frame;
        public AgentsListViewModel(Frame frame)
        {
            _frame = frame;
            LoadAgentsCommand.Execute(null);
        }

        //显示角色列表
        [RelayCommand]
        private void ShowAgentsList()
        {
            _frame.Navigate(new AgentsListPage(_frame));
        }

        // 自动生成 IRelayCommand（不用自己写 ICommand）名称为：LoadAgentsCommand
        [RelayCommand]
        private async Task LoadAgents()
        {
            IsLoading = true;
            StatusMessage = "正在从服务器获取武器信息...";

            var data = new Dictionary<string, string>
            {
                { "language", "zh-CN" }
            };

            string api = API.CreateGetURL("/v1/agents", data);

            try
            {
                var json = await API.httpGet(api);
                Agents.Clear();

                foreach (var node in json["data"])
                {
                    string name = node["displayName"]?.ToString() ?? node["name"]?.ToString() ?? "未知";

                    string icon = node["displayIcon"]?.ToString() ?? "";

                    Agents agents = new()
                    {
                        DisplayName = name,
                        DisplayIcon = icon
                    };

                    Agents.Add(agents);
                }

                StatusMessage = $"武器加载完成（共 {Agents.Count} 项）";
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
