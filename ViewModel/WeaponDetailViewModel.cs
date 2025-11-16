using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ValorantWIKI.Model;
using ValorantWIKI.Server;

namespace ValorantWIKI.ViewModel
{
    public partial class WeaponDetailViewModel : ObservableObject
    {
        private string id;

        public WeaponDetailViewModel(string id)
        {
            this.id = id;
        }

        // 自动属性（通知 UI）
        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string statusMessage = "正在加载武器数据...";

        // 自动通知的集合（UI 自动更新）
        public ObservableCollection<Weapons> Weapon { get; } = new();

        // 新增：当前显示的单个武器（用于详情区绑定）
        [ObservableProperty]
        private Weapons selectedWeapon;

        [RelayCommand]
        private async Task LoadWeaponDetail()
        {
            IsLoading = true;
            StatusMessage = "正在从服务器获取武器信息...";

            var data = new Dictionary<string, string>
            {
                { "language", "zh-CN" }
            };

            string url = "/v1/weapons/" + id;

            string api = API.CreateGetURL(url, data);

            try
            {
                var json = await API.httpGet(api);
                Weapon.Clear();

                var node = json["data"];
                //基本信息
                string name = node["displayName"]?.ToString() ?? node["name"]?.ToString() ?? "未知";
                string icon = node["displayIcon"]?.ToString() ?? "";
                string category = node["category"]?.ToString() ?? "未知";
                string killStreamIcon = node["killStreamIcon"]?.ToString() ?? "";
                string cost = node["shopData"]?["cost"]?.ToString() ?? "0";

                //伤害信息
                string rangeStaartMeters = node["weaponStats"]?["damageRanges"]?[0]?["rangeStartMeters"]?.ToString() ?? "0";
                string rangeEndMeters = node["weaponStats"]?["damageRanges"]?[0]?["rangeEndMeters"]?.ToString() ?? "0";
                string headDamage = node["weaponStats"]?["damageRanges"]?[0]?["headDamage"]?.ToString() ?? "0";
                string bodyDamage = node["weaponStats"]?["damageRanges"]?[0]?["bodyDamage"]?.ToString() ?? "0";
                string legDamage = node["weaponStats"]?["damageRanges"]?[0]?["legDamage"]?.ToString() ?? "0";


                Weapons weapon = new()
                {
                    //基本信息
                    Name = name,
                    DisplayIcon = icon,
                    Category = category,
                    KillStreamIcon = killStreamIcon,
                    Cost = cost,

                    //伤害信息
                    //第一段
                    RangeStartMeters = rangeStaartMeters,
                    RangeEndMeters = rangeEndMeters,
                    HeadDamage = headDamage,
                    BodyDamage = bodyDamage,
                    LegDamage = legDamage
                    //第二段
                };

                Weapon.Add(weapon);
                // 设置当前详情绑定用的单个武器
                SelectedWeapon = weapon;

                StatusMessage = $"武器加载完成（共 {Weapon.Count} 项）";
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
