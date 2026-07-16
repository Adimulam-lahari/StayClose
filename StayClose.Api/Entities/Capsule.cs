namespace StayClose.Api.Entities
{
    public class Capsule
    {
        public int Id { get; set; }

        public int SenderUserId { get; set; }

        public string Content { get; set; } = string.Empty;

        public string Intent { get; set; } = string.Empty; // optional (support, vent, update)

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}