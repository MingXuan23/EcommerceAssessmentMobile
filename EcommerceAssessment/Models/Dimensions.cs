using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EcommerceAssessment.Models
{
    public class Dimensions
    {
        [JsonPropertyName("height")]
        public string Height { get; set; }

        [JsonPropertyName("width")]
        public string Width { get; set; }

        [JsonPropertyName("length")]
        public string Length { get; set; }
    }
}
