using ViewModels;
using Views;
using Microsoft.Extensions.DependencyInjection;


namespace MyTV
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(
                nameof(LoginPage),
                typeof(LoginPage));

            Routing.RegisterRoute(
                nameof(RegisterPage),
                typeof(RegisterPage));
        }
    
    }
}