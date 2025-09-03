using TicketApi.Models;

namespace TicketApi.Repositories
{
    public interface ITicketRepository
    {
        // Get all tickets by status
        Task<IEnumerable<Ticket>> GetTicketsByStatusAsync(string status);

        // Get ticket counts by status
        Task<Dictionary<string, int>> GetStatusCountsAsync();

        // Get ticket by Id
        Task<Ticket?> GetByIdAsync(int id);

        // Add new ticket
        Task<Ticket> AddAsync(Ticket ticket);

        // Update existing ticket
        Task<Ticket?> UpdateAsync(int id, Ticket ticket);

        // Get all ticket groups
        Task<IEnumerable<TicketGroup>> GetGroupsAsync();

        // Get members of a group
        Task<IEnumerable<GroupMember>> GetGroupMembersAsync(int groupId);

        // Get tickets created by a specific user (optionally filtered by ticketId)
        Task<IEnumerable<Ticket>> GetMyTicketsAsync(int createdBy, int? ticketId);
    }
}
