namespace TicketApi.Entities
{
    public class TicketDto
    {
        public int TicketId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }

        public int? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }

        public int? AssignedTo { get; set; }
        public string? AssignedToName { get; set; }

        public int? GroupId { get; set; }
        public string? GroupName { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
