namespace StayClose.Api.Entities
{
    public class DailyPulse
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string Weather { get; set; } = string.Empty;
        public string Energy { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}