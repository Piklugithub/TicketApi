namespace TicketApi.Entities
{
    public class CommentUploadDto
    {
        public int TicketId { get; set; }
        public int UserId { get; set; }
        public string Message { get; set; }

        // Swagger understands this automatically 👇
        public IFormFile? File { get; set; }
    }
}
