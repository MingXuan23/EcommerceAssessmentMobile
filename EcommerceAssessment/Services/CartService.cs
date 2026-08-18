using EcommerceAssessment.Dto;
using EcommerceAssessment.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAssessment.Services
{
    public class CartService : ICartService
    {
        public ObservableCollection<CartItemDto> Carts { get; } = new();

        public CartService() { }

        public string AddCart(ProductDto product)
        {
            var existingItem = Carts.FirstOrDefault(c => c.SkuByUOM == product.SkuByUOM);

            if (existingItem != null)
            {
                int index = Carts.IndexOf(existingItem);
                if (product.Quantity + existingItem.Quantity > product.TotalStock)
                {
                    return "Your carts exceeds maximum stock!";
                }
                existingItem.Quantity += product.Quantity;
                Carts.Remove(existingItem);
                Carts.Insert(index, existingItem);
                Carts[index] = existingItem; // Overwrites the existing item
                return "Your carts quantity was updated!";

            }
            else
            {
                var cart = new CartItemDto()
                {
                    SelectedUOM = product.SelectedUOM,
                    SkuByUOM = product.SkuByUOM,
                    StockColor = product.StockColor,
                    TotalStock = product.TotalStock,
                    ImageUrl = product.ImageUrl,
                    Name = product.Name,
                    Price = product.Price.Value,
                    Quantity = product.Quantity,
                    SumOfPrice = product.Price.Value * product.Quantity
                };
                Carts.Add(cart);
                return "Added to cart!";

            }
        }
        public string RemoveCart(string sku)
        {
            var existingItem = Carts.FirstOrDefault(c => c.SkuByUOM == sku);

            if (existingItem != null)
            {

                Carts.Remove(existingItem);
                return "Remove product from cart!";

            }

            return "Cart Item not found";
        }
        public int GetTotalItems()
        {
            return Carts.Count;
        }

        public string CheckOut()
        {
            if (!Carts.Any())
                return "No items in carts";
            Carts.Clear();
            return "Successful Check out";
        }
        public void ClearCart()
        {
            Carts.Clear();
        }


    }
}
