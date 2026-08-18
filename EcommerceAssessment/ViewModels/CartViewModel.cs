using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcommerceAssessment.Dto;
using EcommerceAssessment.Helpers;
using EcommerceAssessment.Services;
using Microsoft.Maui.Controls.Platform;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EcommerceAssessment.ViewModels
{
    public partial class CartViewModel : ObservableObject
    {
        private readonly ICartService _cartService;

        public ObservableCollection<CartItemDto> CartItems => _cartService.Carts;

        public int TotalItemsCount => CartItems.Count;
        public bool IsCartWithItems => CartItems.Count > 0;

        public decimal GrandTotal => CartItems.Sum(x => (x.Price) * x.Quantity);

        public CartViewModel(ICartService cartService)
        {
            _cartService = cartService;

            CartItems.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(TotalItemsCount));
                OnPropertyChanged(nameof(GrandTotal));
                OnPropertyChanged(nameof(IsCartWithItems));
            };
        }


        [RelayCommand]
        private async Task Checkout()
        {
            // Execute checkout logic
            if(TotalItemsCount <= 0)
            {
                AlertHelper.Alert("Cart status","No items in cart");
                return;
            }
            var res = await AlertHelper.ConfirmAlert("Cart Status", "Are you sure to check out items in cart?");
            if (!res) return;
            var status = _cartService.CheckOut();
            AlertHelper.Alert("Cart Status", status);


        }
        [RelayCommand]
        private void RemoveCart(string sku)
        {
            var status = _cartService.RemoveCart(sku);
            AlertHelper.Alert("Cart Status", status);
            // Execute checkout logic

        }
    }
}
