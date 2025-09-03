using Microsoft.EntityFrameworkCore;
using TicketApi.Entities;
using TicketApi.Models;

namespace TicketApi.Repositories
{
    public class TicketCommentRepository : ITicketCommentRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly string _sharedFolder;

        public TicketCommentRepository(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _sharedFolder = config["AttachmentSettings:BasePath"];
        }

        public async Task<IEnumerable<CommentDto>> GetCommentsByTicketIdAsync(int ticketId)
        {
            var comments = await _context.TicketComments
                .Where(c => c.TicketId == ticketId)
                .Include(c => c.User)
                .Include(c => c.Attachments)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();

            return comments.Select(c => new CommentDto
            {
                CommentId = c.CommentId,
                TicketId = c.TicketId,
                UserId = c.UserId,
                Message = c.Message,
                CreatedAt = c.CreatedAt,
                UserName = c.User?.FullName,
                ProfilePictureBase64 = c.User?.ProfilePicture != null ? Convert.ToBase64String(c.User.ProfilePicture) : null,
                Attachments = c.Attachments?.Select(a => new CommentAttachmentDto
                {
                    AttachmentId = a.AttachmentId,
                    FileName = a.FileName,
                    FilePath = a.FilePath,
                    FileType = a.FileType
                }).ToList()
            }).ToList();
        }

        //public async Task<TicketComment> AddCommentAsync(TicketComment comment, IFormFile? file = null)
        //{
        //    // save comment first
        //    _context.TicketComments.Add(comment);
        //    await _context.SaveChangesAsync(); // this generates CommentId

        //    if (file != null && file.Length > 0)
        //    {
        //        string ext = Path.GetExtension(file.FileName);
        //        string originalFileName = Path.GetFileNameWithoutExtension(file.FileName);
        //        string fileName = $"Ticket_{comment.TicketId}_{originalFileName}{ext}";

        //        string savePath = Path.Combine(_sharedFolder, fileName);

        //        // ensure directory exists
        //        Directory.CreateDirectory(_sharedFolder);

        //        using (var stream = new FileStream(savePath, FileMode.Create))
        //        {
        //            await file.CopyToAsync(stream);
        //        }

        //        var relativePath = $"/CommentAttachment/{fileName}"; // better for frontend usage

        //        var attachment = new CommentAttachment
        //        {
        //            CommentId = comment.CommentId,
        //            FileName = fileName,
        //            FilePath = relativePath,
        //            FileType = file.ContentType,  // <-- use MIME type
        //            UploadedAt = DateTime.UtcNow
        //        };

        //        _context.CommentAttachments.Add(attachment);
        //        await _context.SaveChangesAsync();
        //    }

        //    return comment;
        //}

        public async Task<TicketComment> AddCommentAsync(TicketComment comment, IFormFile? file = null)
        {
            // Save comment first
            _context.TicketComments.Add(comment);
            await _context.SaveChangesAsync(); // generates CommentId

            if (file != null && file.Length > 0)
            {
                string ext = Path.GetExtension(file.FileName);
                string originalFileName = Path.GetFileNameWithoutExtension(file.FileName);
                string fileName = $"Ticket_{comment.TicketId}_{originalFileName}{ext}";

                string savePath = Path.Combine(_sharedFolder, fileName);

                Directory.CreateDirectory(_sharedFolder); // ensure directory exists

                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var relativePath = $"/CommentAttachment/{fileName}"; // relative path for frontend

                var attachment = new CommentAttachment
                {
                    CommentId = comment.CommentId,
                    FileName = fileName,
                    FilePath = relativePath,
                    FileType = file.ContentType,
                    UploadedAt = DateTime.UtcNow
                };

                _context.CommentAttachments.Add(attachment);
                await _context.SaveChangesAsync();
            }

            // 🔑 Re-fetch comment with navigation properties for AutoMapper
            return await _context.TicketComments
                .Include(c => c.User)
                .Include(c => c.Attachments)
                .FirstAsync(c => c.CommentId == comment.CommentId);
        }

    }
}
