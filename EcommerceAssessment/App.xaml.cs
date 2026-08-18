using EcommerceAssessment.Services;

namespace EcommerceAssessment
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var cartService = Handler.MauiContext.Services.GetRequiredService<ICartService>();
            return new Window(new AppShell(cartService));
        }
    }
}