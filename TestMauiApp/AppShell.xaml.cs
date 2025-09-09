namespace TestMauiApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Pages.DetailPage), typeof(Pages.DetailPage));
        }
    }
}
