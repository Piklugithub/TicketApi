using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicketApi.Entities;
using TicketApi.Models;
using TicketApi.Repositories;

namespace TicketApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketCommentsController : ControllerBase
    {
        private readonly ITicketCommentRepository _repo;
        private readonly IMapper _mapper;

        public TicketCommentsController(ITicketCommentRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet("{ticketId}")]
        public async Task<IActionResult> GetComments(int ticketId)
        {
            try
            {
                var comments = await _repo.GetCommentsByTicketIdAsync(ticketId);
                var commentDtos = _mapper.Map<IEnumerable<CommentDto>>(comments);
                return Ok(new { success = true, data = commentDtos });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = ex.Message });
            }
        }

        // POST: api/TicketComments
        //[HttpPost]
        //[RequestSizeLimit(52428800)] // 50 MB
        //public async Task<IActionResult> PostComment([FromForm] CommentDto dto, [FromForm] IFormFile? file)
        //{
        //    try
        //    {
        //        var comment = new TicketComment
        //        {
        //            TicketId = dto.TicketId,
        //            UserId = dto.UserId,
        //            Message = dto.Message,
        //            CreatedAt = DateTime.UtcNow
        //        };

        //        var savedComment = await _repo.AddCommentAsync(comment, file);
        //        var resultDto = _mapper.Map<CommentDto>(savedComment);

        //        return Ok(new { success = true, data = resultDto });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { success = false, error = ex.Message });
        //    }
        //}
        //
        [HttpPost]
        [Consumes("multipart/form-data")] // ✅ Swagger now shows file upload
        [RequestSizeLimit(52428800)] // 50 MB
        public async Task<IActionResult> PostComment([FromForm] CommentUploadDto dto)
        {
            try
            {
                var comment = new TicketComment
                {
                    TicketId = dto.TicketId,
                    UserId = dto.UserId,
                    Message = dto.Message,
                    CreatedAt = DateTime.UtcNow
                };

                var savedComment = await _repo.AddCommentAsync(comment, dto.File);

                // Fetch with navigation properties so mapping works
                var fullComment = await _repo.GetCommentsByTicketIdAsync(savedComment.CommentId);
                if (fullComment == null)
                    return NotFound(new { success = false, error = "Comment not found after save." });

                var resultDto = _mapper.Map<CommentDto>(fullComment);

                return Ok(new { success = true, data = resultDto });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = ex.ToString() });
            }
        }
    }
}
