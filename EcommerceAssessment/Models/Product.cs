using Microsoft.Maui.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EcommerceAssessment.Models
{
    public partial class Product
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("date_modified")]
        public DateTime? DateModified { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("catalog_visibility")]
        public string CatalogVisibility { get; set; }

        [JsonPropertyName("sku")]
        public string Sku { get; set; }

        [JsonPropertyName("regular_price")]
        public string RegularPrice { get; set; }

        [JsonPropertyName("sale_price")]
        public string SalePrice { get; set; }

        [JsonPropertyName("tax_class")]
        public string TaxClass { get; set; }

        [JsonPropertyName("manage_stock")]
        public bool ManageStock { get; set; }

        [JsonPropertyName("in_stock")]
        public bool InStock { get; set; }

        [JsonPropertyName("stock_quantity")]
        public int? StockQuantity { get; set; }

        [JsonPropertyName("weight")]
        public string Weight { get; set; }

        [JsonPropertyName("dimensions")]
        public Dimensions Dimensions { get; set; }

        [JsonPropertyName("backorders_allowed")]
        public bool BackordersAllowed { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("categories")]
        public List<Category> Categories { get; set; }

        [JsonPropertyName("tags")]
        public List<object> Tags { get; set; }

        [JsonPropertyName("images")]
        public List<Image> Images { get; set; }

        [JsonPropertyName("attributes")]
        public List<Attribute> Attributes { get; set; }

        [JsonPropertyName("default_attributes")]
        public List<object> DefaultAttributes { get; set; }

        [JsonPropertyName("bulk_variation_input")]
        public BulkVariationInput BulkVariationInput { get; set; }

        [JsonPropertyName("menu_order")]
        public int MenuOrder { get; set; }

        [JsonPropertyName("variations")]
        public List<Product> Variations { get; set; }

        [JsonPropertyName("custom_fields")]
        public CustomFields CustomFields { get; set; }

        [JsonPropertyName("competitor_product")]
        public bool CompetitorProduct { get; set; }

        [JsonPropertyName("customers")]
        public List<object> Customers { get; set; }

        [JsonPropertyName("custom_fields_v2")]
        public List<object> CustomFieldsV2 { get; set; }

        [JsonPropertyName("redeem_with_coupon_only")]
        public bool? RedeemWithCouponOnly { get; set; }

        [JsonPropertyName("integrations_with_missing_mapping")]
        public object IntegrationsWithMissingMapping { get; set; }

        [JsonPropertyName("composite_product_details")]
        public CompositeProductDetails CompositeProductDetails { get; set; }

        [JsonPropertyName("allowed_variations")]
        public List<JsonElement> AllowedVariations { get; set; }

    }

    //variations
    public partial class Product
    {

        [JsonPropertyName("inventory")]
        public List<Inventory> InventoryList { get; set; }

        [JsonPropertyName("bill_of_materials")]
        public List<object> BillOfMaterials { get; set; }

        [JsonPropertyName("shipping_class_id")]
        public int? ShippingClassId { get; set; }

        [JsonPropertyName("points_earned")]
        public object PointsEarned { get; set; }

        [JsonPropertyName("product_sku")]
        public string ProductSku { get; set; }

        [JsonPropertyName("uom")]
        public string UOM { get; set; }

        [JsonPropertyName("image")]
        public List<Image> ImageList { get; set; }
    }
}
