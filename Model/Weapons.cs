using CommunityToolkit.Mvvm.ComponentModel;

namespace ValorantWIKI.Model
{
    public partial class Weapons : ObservableObject
    {
        [ObservableProperty]
        private string id;

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string category;

        [ObservableProperty]
        private string defaultSkinUuid;

        [ObservableProperty]
        private string displayIcon;

        [ObservableProperty]
        private string killStreamIcon;

        // 伤害
        [ObservableProperty]
        private string rangeStartMeters;

        [ObservableProperty]
        private string rangeEndMeters;

        [ObservableProperty]
        private string headDamage;

        [ObservableProperty]
        private string bodyDamage;

        [ObservableProperty]
        private string legDamage;

        // 价钱
        [ObservableProperty]
        private string cost;
    }
}
