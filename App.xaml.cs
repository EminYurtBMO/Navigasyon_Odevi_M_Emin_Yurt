using Microsoft.Extensions.DependencyInjection;

namespace Navigasyon_Ödevi_M_Emin_Yurt
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new MainPage()));
        }
    }
}
