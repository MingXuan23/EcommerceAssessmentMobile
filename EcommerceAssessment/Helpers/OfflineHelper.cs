using EcommerceAssessment.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EcommerceAssessment.Helpers
{
    public class OfflineHelper
    {
        private const string PRODUCTS = "PRODUCTS";
        public static bool IsOffline()
        {
            bool isOffline = Connectivity.Current.NetworkAccess != NetworkAccess.Internet;
            return isOffline;
        }

        public static void SaveProducts(ProductListDto data)
        {
            var json = JsonSerializer.Serialize(data);
            Preferences.Set(PRODUCTS, json);
        }

        public static ProductListDto GetProducts()
        {
            var json = Preferences.Get(PRODUCTS, "");

            if (string.IsNullOrEmpty(json))
            {
                return new ProductListDto(); // default 
            }

            try
            {
                var data = JsonSerializer.Deserialize<ProductListDto>(json);
                return data;
            }
            catch (Exception ex)
            {
                return new ProductListDto(); // default 
            }

        }
    }
}
