using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EcommerceAssessment.Models
{
    public class CustomFields
    {
        [JsonPropertyName("sales_item")]
        public string SalesItem { get; set; }

        [JsonPropertyName("internal_sales_item")]
        public string InternalSalesItem { get; set; }

        [JsonPropertyName("inventory_item")]
        public string InventoryItem { get; set; }

        [JsonPropertyName("disallow_children_backorders")]
        public string DisallowChildrenBackorders { get; set; }

        [JsonPropertyName("to_hide_during_picking_and_packing")]
        public string ToHideDuringPickingAndPacking { get; set; }

        [JsonPropertyName("date_valid_from")]
        public string DateValidFrom { get; set; }

        [JsonPropertyName("date_valid_to")]
        public string DateValidTo { get; set; }

        [JsonPropertyName("drive_item")]
        public string DriveItem { get; set; }

        [JsonPropertyName("source")]
        public string Source { get; set; }

        [JsonPropertyName("group")]
        public string Group { get; set; }

        [JsonPropertyName("customers")]
        public string Customers { get; set; }

        [JsonPropertyName("price_tags")]
        public string PriceTags { get; set; }

        [JsonPropertyName("discontinued")]
        public string Discontinued { get; set; }

        [JsonPropertyName("article_code")]
        public string ArticleCode { get; set; }

        [JsonPropertyName("barcode")]
        public string Barcode { get; set; }

        [JsonPropertyName("internal_description")]
        public string InternalDescription { get; set; }

        [JsonPropertyName("is_suspended")]
        public string IsSuspended { get; set; }

        [JsonPropertyName("parent_sku")]
        public string ParentSku { get; set; }

        [JsonPropertyName("title_2")]
        public string Title2 { get; set; }

        [JsonPropertyName("supplier_code")]
        public string SupplierCode { get; set; }

        [JsonPropertyName("split_group")]
        public string SplitGroup { get; set; }

        [JsonPropertyName("customer_tiers")]
        public string CustomerTiers { get; set; }

        [JsonPropertyName("lead_time")]
        public object LeadTime { get; set; }

        [JsonPropertyName("ratio_1")]
        public object Ratio1 { get; set; }

        [JsonPropertyName("ratio_2")]
        public object Ratio2 { get; set; }

        [JsonPropertyName("external_id")]
        public object ExternalId { get; set; }

        [JsonPropertyName("conversionrate")]
        public string ConversionRate { get; set; }

        [JsonPropertyName("conversionrategroup")]
        public string ConversionRateGroup { get; set; }

        [JsonPropertyName("variation_barcode")]
        public string VariationBarcode { get; set; }

        [JsonPropertyName("minprice")]
        public string MinPrice { get; set; }

        [JsonPropertyName("to_hide")]
        public string ToHide { get; set; }

        [JsonPropertyName("cost")]
        public string Cost { get; set; }

        [JsonPropertyName("stock_quantity_overwrite")]
        public object StockQuantityOverwrite { get; set; }

        [JsonPropertyName("variation_shelf")]
        public string VariationShelf { get; set; }
    }
}
