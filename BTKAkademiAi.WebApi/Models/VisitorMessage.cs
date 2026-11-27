namespace BTKAkademiAi.WebApi.Models
{
    public class VisitorMessage
    {
        public int VisitorMessageId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string MessageContent { get; set; } = string.Empty;
        public DateTime SendDate { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;
    }
}