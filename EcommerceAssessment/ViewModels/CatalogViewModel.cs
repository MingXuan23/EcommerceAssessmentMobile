using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcommerceAssessment.Dto;
using EcommerceAssessment.Helpers;
using EcommerceAssessment.Models;
using EcommerceAssessment.Services;
using EcommerceAssessment.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAssessment.ViewModels
{
    public partial class CatalogViewModel : ObservableObject
    {
        private readonly IApiService _apiService;
        private readonly ICartService _cartService;

        public CatalogViewModel(IApiService apiService, ICartService cartService)
        {
            _apiService = apiService;
            _cartService = cartService;

            CartItems.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(CartItemCount));

            };
        }

        public ObservableCollection<CartItemDto> CartItems => _cartService.Carts;

        public int CartItemCount => CartItems.Count;



        [ObservableProperty]
        private string searchText = "";

        public ObservableCollection<ProductDto> Products { get; } = new();
        private ProductListDto data { get; set; } = new();


        // This automatically runs every time SearchText changes
        partial void OnSearchTextChanged(string value)
        {
            SearchDataAsync();
        }
        [RelayCommand]
        private async Task LoadDataAsync()
        {
            if (OfflineHelper.IsOffline())
            {
                data = OfflineHelper.GetProducts();
            }
            else
            {
                data = await _apiService.GetProducts();
            }


            await SearchDataAsync();
        }

        [RelayCommand]
        private async Task SearchDataAsync()
        {
            Products.Clear();
            var text = searchText;
            await Task.Delay(300); //debounce
            if (searchText != text) return;

            if (data?.products != null)
            {
                var key = searchText.ToLower();
                var list = data.products.Where(x => string.Join("|", x.Name, x.Sku).ToLower().Contains(key));
                foreach (var item in list)
                {
                    item.UpdateUOM();
                    Products.Add(item);
                }
            }
        }

        [RelayCommand]
        private void Increase(int id)
        {
            var product = Products.FirstOrDefault(x => x.Id == id);
            if (product == null) return;

            if (product.TotalStock <= 0)
            {
                AlertHelper.Alert("Alert", "This product is out of stock");
                return;
            }

            if (product.Quantity == product.TotalStock)
            {
                AlertHelper.Alert("Alert", "You have reached maximum stock");
                return;
            }
            product.Quantity++;

            product.Quantity = Math.Min((int)product.TotalStock, Math.Max(0, product.Quantity));
        }

        [RelayCommand]
        private void Decrease(int id)
        {
            var product = Products.FirstOrDefault(x => x.Id == id);
            if (product == null) return;

            if (product.TotalStock <= 0)
            {
                AlertHelper.Alert("Alert", "This product is out of stock");
                return;
            }

            if (product.Quantity == 0)
            {
                AlertHelper.Alert("Alert", "Stock cannot be negative");
                return;
            }
            product.Quantity--;

            product.Quantity = Math.Min((int)product.TotalStock, Math.Max(0, product.Quantity));
        }

        [RelayCommand]
        private async Task GoToCart()
        {
            await Shell.Current.GoToAsync(nameof(CartPage));
        }

        [RelayCommand]
        private void AddtoCart(int id)
        {
            var product = Products.FirstOrDefault(x => x.Id == id);
            if (product == null) return;

            if (product.Quantity <= 0)
            {
                AlertHelper.Alert("Alert", "You need to add at one item into cart");
                return;
            }
            var status = _cartService.AddCart(product);
            AlertHelper.Alert("Alert", status);
            product.Quantity = 0; //reset quantity after save to cart


        }
    }
}
