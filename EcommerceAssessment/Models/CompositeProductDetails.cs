using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EcommerceAssessment.Models
{
    public class CompositeProductDetails
    {
        [JsonPropertyName("per_item_pricing")]
        public bool PerItemPricing { get; set; }

        [JsonPropertyName("components")]
        public List<Component> Components { get; set; }
    }
}
