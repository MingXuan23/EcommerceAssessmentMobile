using CommunityToolkit.Mvvm.ComponentModel;
using EcommerceAssessment.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAssessment.Dto
{
    [INotifyPropertyChanged]
    public partial class ProductDto : Product
    {
        public string ImageUrl
        {
            get
            {
                if (!Images.Any())
                    return null;

                return Images.OrderBy(x => x.Position).Select(x => x.Src).FirstOrDefault();
            }
        }
        [ObservableProperty]
        private string _selectedUOM = null;

        partial void OnSelectedUOMChanged(string value)
        {
            // Call your other method here
            UpdateUOM();
        }
        //public string SelectedUOM { get { return _selectedUOM; } set { _selectedUOM = value; } }


        public List<string> Options
        {
            get
            {
                return Attributes.FirstOrDefault(x => x.Name == "UOM")?.Options ?? new List<string>();
            }
        }


        [ObservableProperty]
        private int _quantity = 0;

        // public int Quantity { get { return _quantity; } set { _quantity = value; } }

        public Product selectedProduct { get; set; }



        public void UpdateUOM()
        {

            if (SelectedUOM == null)
                SelectedUOM = Options.FirstOrDefault();

            // Match against the variation's UOM property
            selectedProduct = Variations.FirstOrDefault(x => x.UOM == SelectedUOM);

            TotalStock = selectedProduct?.InventoryList?.Sum(x => x.StockQuantity) ?? 0;
            TotalStock = Math.Max(TotalStock, 0);
            StockColor = TotalStock > 0 ? Colors.Green : Colors.Red;
            SkuByUOM = selectedProduct?.Sku;


            if (selectedProduct != null && decimal.TryParse(selectedProduct.RegularPrice, out var parsedPrice))
                Price = parsedPrice;
            else
                Price = null;
        }

        [ObservableProperty]

        private double _totalStock;
        [ObservableProperty]

        private Color _stockColor;
        [ObservableProperty]

        private decimal? _price;
        [ObservableProperty]

        private string _skuByUOM;


    }
}
