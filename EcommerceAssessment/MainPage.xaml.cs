using EcommerceAssessment.Services;
using System.Threading.Tasks;

namespace EcommerceAssessment
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object? sender, EventArgs e)
        {
            ApiService api = new ApiService(new HttpClient());

            var result = await api.GetProducts();

            var variation = result.products.Where(x => x.Variations.Count >= 2).ToList();


        }
    }
}
