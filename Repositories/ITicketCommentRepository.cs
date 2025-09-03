using TicketApi.Entities;
using TicketApi.Models;

namespace TicketApi.Repositories
{
    public interface ITicketCommentRepository
    {
        Task<IEnumerable<CommentDto>> GetCommentsByTicketIdAsync(int ticketId);
        Task<TicketComment> AddCommentAsync(TicketComment comment, IFormFile? file = null);
    }
}
