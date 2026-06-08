using B0626_Mannan_Baig_Innovaxel_Backend_Developer.DTO;
using B0626_Mannan_Baig_Innovaxel_Backend_Developer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace B0626_Mannan_Baig_Innovaxel_Backend_Developer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly EventRegistrationSystemContext _context;

        public RegistrationController(EventRegistrationSystemContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserDto dto)
        {
            using var transaction =
                await _context.Database.BeginTransactionAsync();

            var ev = await _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.Id == dto.EventId);

            if (ev == null)
            {
                return NotFound("Event not found");
            }

            int activeRegistrations = ev.Registrations
                .Count(r => r.IsCancelled == false);

            if (activeRegistrations >= ev.TotalSeats)
            {
                return BadRequest("Event full");
            }

            bool alreadyRegistered = ev.Registrations
                .Any(r => r.UserName == dto.UserName &&
                          r.IsCancelled == false);

            if (alreadyRegistered)
            {
                return Conflict("Already registered");
            }

            var registration = new Registration
            {
                UserName = dto.UserName,
                EventId = dto.EventId,
                RegisteredAt = DateTime.UtcNow,
                IsCancelled = false
            };

            try
            {
                _context.Registrations.Add(registration);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict("User already registered (database constraint)");
            }

            await transaction.CommitAsync();

            return Ok(new
            {
                registration.RegId,
                registration.UserName,
                registration.EventId,
                registration.RegisteredAt,
                registration.IsCancelled
            });
        }


        [HttpPost("cancel")]
        public async Task<IActionResult> Cancel(CancelRegistrationDto dto)
        {
            var registration = await _context.Registrations
                .FirstOrDefaultAsync(r => r.EventId == dto.EventId && r.UserName == dto.UserName && !r.IsCancelled);

            if (registration == null)
            {
                return NotFound("Active registration not found for this user and event.");
            }

         
            registration.IsCancelled = true;
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Registration successfully cancelled." });
        }
    }
}



