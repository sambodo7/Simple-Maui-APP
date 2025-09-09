using TestMauiApp.ViewModel;

namespace TestMauiApp.Pages;

public partial class DetailPage : ContentPage
{
	public DetailPage(DetialPageViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}