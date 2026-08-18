using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EcommerceAssessment.Models
{
    public class Inventory
    {
        [JsonPropertyName("branch_id")]
        public int BranchId { get; set; }

        [JsonPropertyName("batch_id")]
        public object BatchId { get; set; }

        [JsonPropertyName("stock_quantity")]
        public double StockQuantity { get; set; }

        [JsonPropertyName("physical_stock_quantity")]
        public double PhysicalStockQuantity { get; set; }
    }
}
