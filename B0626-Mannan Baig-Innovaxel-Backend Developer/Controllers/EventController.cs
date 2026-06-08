using B0626_Mannan_Baig_Innovaxel_Backend_Developer.DTO;
using B0626_Mannan_Baig_Innovaxel_Backend_Developer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace B0626_Mannan_Baig_Innovaxel_Backend_Developer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly EventRegistrationSystemContext _context;

        public EventController(EventRegistrationSystemContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent(CreateEventDto dto)
        {
            if (dto.TotalSeats <= 0)
            {
                return BadRequest("Seats must be greater than 0");
            }

            if (dto.EventDate <= DateTime.Now)
            {
                return BadRequest("Event date must be future");
            }

            bool exists = _context.Events.Any(e => e.Name == dto.Name);

            if (exists)
            {
                return Conflict("Event already exists");
            }

            var ev = new Event
            {
                Name = dto.Name,
                TotalSeats = dto.TotalSeats,
                EventDate = dto.EventDate
                
            };

            _context.Events.Add(ev);

            await _context.SaveChangesAsync();

            return Ok(ev);
        }
        [HttpGet]
        public async Task<IActionResult> GetEvents(bool upcomingOnly = false)
        {
            var query = _context.Events
                .Include(e => e.Registrations)
                .AsQueryable();

            if (upcomingOnly)
            {
                query = query.Where(e => e.EventDate > DateTime.Now);
            }

            var result = query
                .Select(e => new
                {
                    e.Id,
                    e.Name,
                    e.EventDate,
                    e.TotalSeats,

                    TotalRegistrations = e.Registrations
                        .Count(r => !r.IsCancelled),

                    AvailableSeats = e.TotalSeats -
                        e.Registrations.Count(r => !r.IsCancelled)
                })
                .OrderBy(e => e.EventDate)
                .ToList();

            return Ok(result);
        }
    }
}
