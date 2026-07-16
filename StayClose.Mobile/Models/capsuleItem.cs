using System.Text.Json.Serialization;

namespace StayClose.Mobile.Models
{
    public class CapsuleItem
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("senderName")]
        public string SenderName { get; set; } = "";

        [JsonPropertyName("content")]
        public string Content { get; set; } = "";

        [JsonPropertyName("intent")]
        public string Intent { get; set; } = "";

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}