using Microsoft.EntityFrameworkCore;
using TicketApi.Models;
using System.Linq;

namespace TicketApi.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly ApplicationDbContext _context;
        public TicketRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Ticket>> GetTicketsByStatusAsync(string status) =>
            await _context.Tickets
                .Where(t => t.Status == status)
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedMember)
                .Include(t => t.TicketGroup)
                .ToListAsync();

        public async Task<Dictionary<string, int>> GetStatusCountsAsync()
        {
            var counts = await _context.Tickets
                .GroupBy(t => t.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            { "Active", 0 },
            { "Resolved", 0 },
            { "On Hold", 0 },
            { "Open", 0 }
        };

            foreach (var c in counts)
            {
                if (c.Status != null && dict.ContainsKey(c.Status))
                    dict[c.Status] = c.Count;
            }

            return dict;
        }

        public async Task<Ticket?> GetByIdAsync(int id) =>
            await _context.Tickets
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedMember)
                .Include(t => t.TicketGroup)
                .FirstOrDefaultAsync(t => t.TicketId == id);

        public async Task<Ticket> AddAsync(Ticket ticket)
        {
            ticket.CreatedAt = DateTime.UtcNow;
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
            return ticket;
        }

        public async Task<Ticket?> UpdateAsync(int id, Ticket ticket)
        {
            var existing = await _context.Tickets.FindAsync(id);
            if (existing == null) return null;

            existing.Title = ticket.Title;
            existing.Description = ticket.Description;
            existing.Status = ticket.Status;
            existing.Priority = ticket.Priority;
            existing.AssignedTo = ticket.AssignedTo;
            existing.GroupId = ticket.GroupId;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<IEnumerable<TicketGroup>> GetGroupsAsync() =>
            await _context.TicketGroups.ToListAsync();

        public async Task<IEnumerable<GroupMember>> GetGroupMembersAsync(int groupId) =>
            await _context.GroupMembers
                .Where(m => m.GroupId == groupId)
                .ToListAsync();

        public async Task<IEnumerable<Ticket>> GetMyTicketsAsync(int createdBy, int? ticketId)
        {
            IQueryable<Ticket> query = _context.Tickets
                .Where(t => t.CreatedBy == createdBy)
                .Include(t => t.AssignedMember)
                .Include(t => t.TicketGroup);

            if (ticketId.HasValue)
                query = query.Where(t => t.TicketId == ticketId);

            return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        }
    }
}
