using CommunityToolkit.Mvvm.ComponentModel;

namespace TestMauiApp.ViewModel
{
    [QueryProperty("Text", "Text")]
    public partial class DetialPageViewModel : ObservableObject
    {
        [ObservableProperty]
        string text;
    }
}
