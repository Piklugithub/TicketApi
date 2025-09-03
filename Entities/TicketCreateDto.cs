namespace TicketApi.Entities
{
    public class TicketCreateDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? Priority { get; set; } = "Medium";
        public int? CreatedBy { get; set; }
        public int? AssignedTo { get; set; }
        public int? GroupId { get; set; }
    }
}
