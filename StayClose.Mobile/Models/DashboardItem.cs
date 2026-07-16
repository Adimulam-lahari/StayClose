using System.Text.Json.Serialization;

namespace StayClose.Mobile.Models
{
    public class DashboardItem
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "";

        [JsonPropertyName("user")]
        public string User { get; set; } = "";

        [JsonPropertyName("content")]
        public string Content { get; set; } = "";

        [JsonPropertyName("time")]
        public DateTime Time { get; set; }
    }
}