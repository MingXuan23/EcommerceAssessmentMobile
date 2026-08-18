using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EcommerceAssessment.Models
{
    public class BulkVariationInput
    {
        [JsonPropertyName("bulk_variation_form")]
        public bool BulkVariationForm { get; set; }

        [JsonPropertyName("columns")]
        public object Columns { get; set; }

        [JsonPropertyName("rows")]
        public object Rows { get; set; }
    }
}
