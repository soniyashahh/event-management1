using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Data;
using Api.Models;
using Api.Models.DTOs; // DTOs namespace

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EventsController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/events
        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] Event newEvent)
        {
            if (newEvent == null)
                return BadRequest("Invalid event data.");

            // Convert to UTC for PostgreSQL timestamp with time zone
            newEvent.StartTime = newEvent.StartTime.ToUniversalTime();
            newEvent.EndTime = newEvent.EndTime.ToUniversalTime();

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            // Return DTO instead of full entity
            var responseDto = new EventResponseDto
            {
                Id = newEvent.Id,
                Name = newEvent.Name,
                Location = newEvent.Location,
                StartTime = newEvent.StartTime,
                EndTime = newEvent.EndTime,
                MaxCapacity = newEvent.MaxCapacity,
                Attendees = new List<AttendeeResponseDto>()
            };

            return CreatedAtAction(nameof(GetEventById), new { id = newEvent.Id }, responseDto);
        }

        // GET: api/events
        [HttpGet]
        public async Task<IActionResult> GetEvents()
        {
            var events = await _context.Events
                .Include(e => e.Attendees)
                .Where(e => e.StartTime > DateTime.UtcNow)
                .ToListAsync();

            var eventDtos = events.Select(ev => new EventResponseDto
            {
                Id = ev.Id,
                Name = ev.Name,
                Location = ev.Location,
                StartTime = ev.StartTime,
                EndTime = ev.EndTime,
                MaxCapacity = ev.MaxCapacity,
                Attendees = ev.Attendees.Select(a => new AttendeeResponseDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Email = a.Email,
                    EventId = a.EventId
                }).ToList()
            });

            return Ok(eventDtos);
        }

        // GET: api/events/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventById(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null)
                return NotFound("Event not found.");

            var responseDto = new EventResponseDto
            {
                Id = ev.Id,
                Name = ev.Name,
                Location = ev.Location,
                StartTime = ev.StartTime,
                EndTime = ev.EndTime,
                MaxCapacity = ev.MaxCapacity,
                Attendees = ev.Attendees.Select(a => new AttendeeResponseDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Email = a.Email,
                    EventId = a.EventId
                }).ToList()
            };

            return Ok(responseDto);
        }

        // POST: api/events/{eventId}/register
        [HttpPost("{eventId}/register")]
        public async Task<IActionResult> RegisterAttendee(int eventId, [FromBody] AttendeeCreateDto dto)
        {
            var ev = await _context.Events.Include(e => e.Attendees)
                        .FirstOrDefaultAsync(e => e.Id == eventId);
            if (ev == null)
                return NotFound("Event not found");

            if (ev.Attendees.Any(a => a.Email == dto.Email))
                return BadRequest("Attendee already registered.");

            if (ev.Attendees.Count >= ev.MaxCapacity)
                return BadRequest("Event is fully booked.");

            var attendee = new Attendee
            {
                Name = dto.Name,
                Email = dto.Email,
                EventId = eventId
            };

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            var responseDto = new AttendeeResponseDto
            {
                Id = attendee.Id,
                Name = attendee.Name,
                Email = attendee.Email,
                EventId = attendee.EventId
            };

            return Ok(responseDto);
        }

        // GET: api/events/{eventId}/attendees?page=1&pageSize=10
        [HttpGet("{eventId}/attendees")]
        public async Task<IActionResult> GetAttendees(int eventId, int page = 1, int pageSize = 10)
        {
            var ev = await _context.Events.FindAsync(eventId);
            if (ev == null)
                return NotFound("Event not found.");

            var attendees = await _context.Attendees
                .Where(a => a.EventId == eventId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new AttendeeResponseDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Email = a.Email,
                    EventId = a.EventId
                })
                .ToListAsync();

            return Ok(attendees);
        }
    }
}
