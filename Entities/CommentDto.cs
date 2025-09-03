namespace TicketApi.Entities
{
    public class CommentDto
    {
        public int CommentId { get; set; }
        public int TicketId { get; set; }
        public int UserId { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? UserName { get; set; }
        public string? ProfilePictureBase64 { get; set; }
        public List<CommentAttachmentDto>? Attachments { get; set; }
    }
}
