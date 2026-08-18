using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EcommerceAssessment.Models
{
    public class Component
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("sequence")]
        public int Sequence { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("products")]
        public List<Product> Products { get; set; }

        [JsonPropertyName("number_of_different_products_allowed")]
        public int? NumberOfDifferentProductsAllowed { get; set; }

        [JsonPropertyName("minimum_quantity")]
        public int? MinimumQuantity { get; set; }

        [JsonPropertyName("maximum_quantity")]
        public int? MaximumQuantity { get; set; }

        [JsonPropertyName("different_sku_free_quantity")]
        public int? DifferentSkuFreeQuantity { get; set; }

        [JsonPropertyName("discount_percentage")]
        public double? DiscountPercentage { get; set; }

        [JsonPropertyName("discount_on_regular_price")]
        public double? DiscountOnRegularPrice { get; set; }

        [JsonPropertyName("discount_amount")]
        public double? DiscountAmount { get; set; }

        [JsonPropertyName("price")]
        public double? Price { get; set; }

        [JsonPropertyName("composite_minimum_order")]
        public int? CompositeMinimumOrder { get; set; }

        [JsonPropertyName("minimum_different_products_allowed")]
        public int? MinimumDifferentProductsAllowed { get; set; }

        [JsonPropertyName("maximum_different_products_allowed")]
        public int? MaximumDifferentProductsAllowed { get; set; }

        [JsonPropertyName("scale_up_ratio")]
        public double? ScaleUpRatio { get; set; }

        [JsonPropertyName("optional")]
        public bool Optional { get; set; }

        [JsonPropertyName("allowed_variations")]
        public List<JsonElement> AllowedVariations { get; set; }
    }
}
