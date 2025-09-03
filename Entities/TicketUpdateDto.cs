namespace TicketApi.Entities
{
    public class TicketUpdateDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public int? AssignedTo { get; set; }
        public int? GroupId { get; set; }
    }
}
