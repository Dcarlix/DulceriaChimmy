using DulceriaChimmy.Views;

namespace DulceriaChimmy
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Ingresar), typeof(Ingresar));
        }
    }
}
