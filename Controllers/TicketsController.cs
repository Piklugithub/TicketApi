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
    public class TicketsController : ControllerBase
    {
        private readonly ITicketRepository _repo;
        private readonly IMapper _mapper;

        public TicketsController(ITicketRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet("StatusCounts")]
        public async Task<IActionResult> GetStatusCounts()
        {
            var counts = await _repo.GetStatusCountsAsync();
            //return Ok(new { success = true, data = counts });
            return Ok(new
            {
                success = true,
                message = "Ticket status counts fetched successfully",
                data = new
                {
                    active = counts["Active"],
                    resolved = counts["Resolved"],
                    onHold = counts["On Hold"],
                    open = counts["Open"]
                }
            });
        }

        [HttpGet("GetTicketsByStatus/{status}")]
        public async Task<IActionResult> GetTicketsByStatus(string status)
        {
            try
            {
                var tickets = await _repo.GetTicketsByStatusAsync(status);
                var ticketsDto = _mapper.Map<IEnumerable<TicketDto>>(tickets);
                return Ok(new { success = true, data = ticketsDto });
            }
            catch (Exception ex) { 
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("my-tickets")]
        public async Task<IActionResult> GetMyTickets([FromQuery] int createdBy, [FromQuery] int? ticketId)
        {
            var tickets = await _repo.GetMyTicketsAsync(createdBy, ticketId);
            var ticketsDto = _mapper.Map<IEnumerable<TicketDto>>(tickets);
            return Ok(ticketsDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicketById(int id)
        {
            var ticket = await _repo.GetByIdAsync(id);
            if (ticket == null) return NotFound();
            return Ok(_mapper.Map<TicketDto>(ticket));
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateTicket([FromBody] TicketCreateDto dto)
        {
            var ticket = _mapper.Map<Ticket>(dto);
            var created = await _repo.AddAsync(ticket);
            return Ok(_mapper.Map<TicketDto>(created));
        }

        [HttpPut("edit/{id}")]
        public async Task<IActionResult> UpdateTicket(int id, [FromBody] TicketCreateDto dto)
        {
            var ticket = _mapper.Map<Ticket>(dto);
            var updated = await _repo.UpdateAsync(id, ticket);
            if (updated == null) return NotFound();
            return Ok(_mapper.Map<TicketDto>(updated));
        }

        [HttpGet("groups")]
        public async Task<IActionResult> GetGroups()
        {
            var groups = await _repo.GetGroupsAsync();
            return Ok(groups);
        }

        [HttpGet("group-members/{groupId}")]
        public async Task<IActionResult> GetGroupMembers(int groupId)
        {
            var members = await _repo.GetGroupMembersAsync(groupId);
            return Ok(members);
        }
    }
}
