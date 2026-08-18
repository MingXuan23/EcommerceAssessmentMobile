using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAssessment.Dto
{
    public class CartItemDto
    {
        public string SkuByUOM { get; set; }
        public string SelectedUOM { get; set; }
        public double TotalStock { get; set; }
        public Color StockColor { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public int Quantity { get; set; }
        public decimal SumOfPrice { get; set; }
    }
}
