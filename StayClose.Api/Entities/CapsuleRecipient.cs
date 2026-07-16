namespace StayClose.Api.Entities
{
    public class CapsuleRecipient
    {
        public int Id { get; set; }

        public int CapsuleId { get; set; }

        public int RecipientUserId { get; set; }
    }
}