using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using ValorantWIKI.Model;

namespace ValorantWIKI.ViewModel.Design
{
    // 仅用于设计时预览（需要无参构造）
    public class WeaponDetailDesignViewModel : ObservableObject
    {
        public WeaponDetailDesignViewModel()
        {
            SelectedWeapon = new Weapons
            {
                Name = "经典武器",
                DisplayIcon = "https://via.placeholder.com/512x124.png?text=Weapon+Icon"
            };

            Weapon = new ObservableCollection<Weapons>();
            for (int i = 1; i <= 6; i++)
            {
                Weapon.Add(new Weapons
                {
                    Name = $"皮肤 {i}",
                    DisplayIcon = "https://via.placeholder.com/512x220.png?text=Skin"
                });
            }
        }

        private Weapons selectedWeapon;
        public Weapons SelectedWeapon
        {
            get => selectedWeapon;
            set => SetProperty(ref selectedWeapon, value);
        }

        public ObservableCollection<Weapons> Weapon { get; } = new();
    }
}