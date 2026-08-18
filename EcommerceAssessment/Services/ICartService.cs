using EcommerceAssessment.Dto;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAssessment.Services
{
    public interface ICartService
    {
        ObservableCollection<CartItemDto> Carts { get; }
        string AddCart(ProductDto product);
        string RemoveCart(string sku);
        string CheckOut();

        int GetTotalItems();
        void ClearCart();
    }
}
