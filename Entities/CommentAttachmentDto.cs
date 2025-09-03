namespace TicketApi.Entities
{
    public class CommentAttachmentDto
    {
        public int AttachmentId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
    }
}
