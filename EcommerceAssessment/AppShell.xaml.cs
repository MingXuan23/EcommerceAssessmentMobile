

using EcommerceAssessment.Helpers;
using EcommerceAssessment.Services;
using System.Threading.Tasks;

namespace EcommerceAssessment
{
    public partial class AppShell : Shell
    {
        private readonly ICartService _cartService;
        public AppShell(ICartService cartService)
        {
            InitializeComponent();
            _cartService = cartService;
        }

        public void UpdateTitle(string title = "Categories Name", string companyName = "Company Name")
        {
            TitleLabel.Text = title;
            CompanyLabel.Text = companyName;
        }

        
        private async void MoreButton_Clicked(object sender, EventArgs e)
        {
            var currentPage = Shell.Current?.CurrentPage;
            if (currentPage is Views.CartPage)
            {
                var result = await AlertHelper.Actions("Options", "Clear cart");

                if (result == "Clear cart")
                {
                    _cartService.ClearCart();
                    AlertHelper.Alert("Cart status", "Your cart was cleared");
                }
            }
            
           
        }
        //protected override void OnNavigated(ShellNavigatedEventArgs args)
        //{
        //    base.OnNavigated(args);

        //    BackButton.IsVisible = Navigation.NavigationStack.Count > 1;

        //}

        //private void BackButton_Clicked(object sender, EventArgs e)
        //{
        //    Navigation.PopAsync();
        //}
    }
}
