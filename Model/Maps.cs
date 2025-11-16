using CommunityToolkit.Mvvm.ComponentModel;

namespace ValorantWIKI.Model
{
    public partial class Maps : ObservableObject
    {
        [ObservableProperty]
        private string id;

        [ObservableProperty]
        private string displayName;

        [ObservableProperty]
        private string tacticalDescription;

        [ObservableProperty]
        private string displayIcon;

        [ObservableProperty]
        private string stylizedBackgroundImage;

        [ObservableProperty]
        private string splash;
    }
}
