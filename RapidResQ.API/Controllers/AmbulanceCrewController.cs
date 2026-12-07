using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RapidResQ.API.Data;
using RapidResQ.API.DTOs;
using RapidResQ.API.Models;

namespace RapidResQ.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AmbulanceCrewController : ControllerBase
    {
        private readonly RapidResQDbContext _context;

        public AmbulanceCrewController(RapidResQDbContext context)
        {
            _context = context;
        }

        // GET: api/AmbulanceCrew
        [HttpGet]
        public async Task<IActionResult> GetAmbulanceCrews()
        {
            var crews = await _context.AmbulanceCrews.ToListAsync();

            return Ok(crews);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetAmbulanceCrew(int id)
        {
            var crew = await _context.AmbulanceCrews.FindAsync(id);

            if (crew == null)
                return NotFound();

            return Ok(crew);
        }



        [HttpGet("{id}/availability")]
        public async Task<IActionResult> GetAvailability(int id)
        {
            var crew = await _context.AmbulanceCrews
                .FirstOrDefaultAsync(c => c.CrewId == id);

            if (crew == null)
            {
                return NotFound(new
                {
                    message = "Ambulance crew not found."
                });
            }

            return Ok(new
            {
                crewId = crew.CrewId,
                driverName = crew.DriverName,
                paramedicName = crew.ParamedicName,
                ambulanceNumber = crew.AmbulanceNumber,
                availabilityStatus = crew.AvailabilityStatus
            });
        }



        [HttpGet("availability")]
        public async Task<IActionResult> GetAllCrewAvailability()
        {
            var crews = await _context.AmbulanceCrews
                .Select(c => new
                {
                    crewId = c.CrewId,
                    driverName = c.DriverName,
                    paramedicName = c.ParamedicName,
                    ambulanceNumber = c.AmbulanceNumber,
                    availabilityStatus = c.AvailabilityStatus
                })
                .ToListAsync();

            return Ok(crews);
        }



        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableCrews()
        {
            var crews = await _context.AmbulanceCrews
                .Where(c => c.AvailabilityStatus == "Available")
                .Select(c => new
                {
                    crewId = c.CrewId,
                    driverName = c.DriverName,
                    paramedicName = c.ParamedicName,
                    ambulanceNumber = c.AmbulanceNumber,
                    availabilityStatus = c.AvailabilityStatus
                })
                .ToListAsync();

            return Ok(crews);
        }


        // POST: api/AmbulanceCrew
        [HttpPost]
        public async Task<IActionResult> CreateAmbulanceCrew(AmbulanceCrew crew)
        {
            _context.AmbulanceCrews.Add(crew);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetAmbulanceCrews),
                new { id = crew.CrewId },
                crew
            );
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAmbulanceCrew(int id, AmbulanceCrew crew)
        {
            if (id != crew.CrewId)
                return BadRequest();

            _context.Entry(crew).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }


        //niuhniuh

        [HttpPut("{id}/availability")]
        public async Task<IActionResult> UpdateAvailability(
    int id,
    CrewAvailabilityUpdateDto dto)
        {
            var crew = await _context.AmbulanceCrews
                .FirstOrDefaultAsync(c => c.CrewId == id);

            if (crew == null)
            {
                return NotFound(new
                {
                    message = "Ambulance crew not found."
                });
            }

            var allowedStatuses = new[]
            {
        "Available",
        "Busy",
        "Unavailable"
    };

            if (!allowedStatuses.Contains(
                dto.AvailabilityStatus,
                StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    message =
                        "Availability status must be Available, Busy, or Unavailable."
                });
            }

            crew.AvailabilityStatus =
                dto.AvailabilityStatus.Trim();

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Crew availability updated successfully.",
                crewId = crew.CrewId,
                availabilityStatus = crew.AvailabilityStatus
            });
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAmbulanceCrew(int id)
        {
            var crew = await _context.AmbulanceCrews.FindAsync(id);

            if (crew == null)
                return NotFound();

            _context.AmbulanceCrews.Remove(crew);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}