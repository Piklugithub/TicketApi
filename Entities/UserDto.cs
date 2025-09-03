namespace TicketApi.Entities
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? ProfilePictureBase64 { get; set; }
    }
}
