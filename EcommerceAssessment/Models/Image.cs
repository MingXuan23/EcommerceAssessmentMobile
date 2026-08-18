using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EcommerceAssessment.Models
{
    public class Image
    {
        [JsonPropertyName("src")]
        public string Src { get; set; }

        [JsonPropertyName("src_small")]
        public string SrcSmall { get; set; }

        [JsonPropertyName("src_medium")]
        public string SrcMedium { get; set; }

        [JsonPropertyName("src_large")]
        public string SrcLarge { get; set; }

        [JsonPropertyName("youtube_video_url")]
        public string YoutubeVideoUrl { get; set; }

        [JsonPropertyName("position")]
        public int Position { get; set; }
    }
}
