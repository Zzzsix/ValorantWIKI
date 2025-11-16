using CommunityToolkit.Mvvm.ComponentModel;

namespace ValorantWIKI.Model
{
    public partial class Agents : ObservableObject
    {
        //角色
        [ObservableProperty]
        private string id;

        [ObservableProperty]
        private string displayName;

        [ObservableProperty]
        private string description;

        [ObservableProperty]
        private string displayIcon;

        [ObservableProperty]
        private string fullPortrait;

        [ObservableProperty]
        private string background;

        [ObservableProperty]
        private string backgroundGradientColors;

        //职位
        [ObservableProperty]
        private string roleid;

        [ObservableProperty]
        private string roleName;

        [ObservableProperty]
        private string roleDescription;

        [ObservableProperty]
        private string roledisplayIcon;

        //技能1
        [ObservableProperty]
        private string ability1Slot;

        [ObservableProperty]
        private string ability1Name;

        [ObservableProperty]
        private string ability1Description;

        [ObservableProperty]
        private string ability1displayIcon;

        //技能2
        [ObservableProperty]
        private string ability2Slot;

        [ObservableProperty]
        private string ability2Name;

        [ObservableProperty]
        private string ability2Description;

        [ObservableProperty]
        private string ability2displayIcon;

        //技能3
        [ObservableProperty]
        private string ability3Slot;

        [ObservableProperty]
        private string ability3Name;

        [ObservableProperty]
        private string ability3Description;

        [ObservableProperty]
        private string ability3displayIcon;

        //技能4
        [ObservableProperty]
        private string ability4Slot;

        [ObservableProperty]
        private string ability4Name;

        [ObservableProperty]
        private string ability4Description;

        [ObservableProperty]
        private string ability4displayIcon;
    }
}
