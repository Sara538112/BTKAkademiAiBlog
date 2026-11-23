namespace BTKAkademiAi.WebUI.Areas.Admin.Models
{
    public class EmailReplyViewModel
    {
        public string? SenderFullName { get; set; }
        public string? SenderEmail { get; set; }
        public string? MessageSubject { get; set; }
        public string? MessageDetail { get; set; }   // gelen mail
        public string? Tone { get; set; } = "Profesyonel";
        public string? GeneratedReply { get; set; }  // AI taslağı, düzenlenebilir
        public string? Success { get; set; }
        public string? Error { get; set; }
    }
}