using RapidResQ.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RapidResQ.API.Data;
using RapidResQ.API.DTOs;
using RapidResQ.API.Models;

namespace RapidResQ.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
 

    public class EmergencyRequestController : ControllerBase
    {
        private readonly RapidResQDbContext _context;
        private readonly SmartCrewAssignmentService _smartCrewAssignmentService;
        private readonly PendingEmergencyAssignmentService _pendingEmergencyAssignmentService;

         public EmergencyRequestController(
         RapidResQDbContext context,
         SmartCrewAssignmentService smartCrewAssignmentService,
         PendingEmergencyAssignmentService pendingEmergencyAssignmentService)
        {
            _context = context;
            _smartCrewAssignmentService = smartCrewAssignmentService;
            _pendingEmergencyAssignmentService = pendingEmergencyAssignmentService;

        }
        // GET: api/EmergencyRequest
        [HttpGet]
        public async Task<IActionResult> GetEmergencyRequests()
        {
            var requests = await _context.EmergencyRequests
                .Where(e => !e.IsDeleted)
                .Include(e => e.User)
                .Include(e => e.Hospital)
                .Include(e => e.Crew)
                .Select(e => new EmergencyRequestResponseDto
                {
                    RequestId = e.RequestId,

                    UserId = e.UserId,
                    UserName = e.User != null
                        ? e.User.Name
                        : null,

                    HospitalId = e.HospitalId,
                    HospitalName = e.Hospital != null
                        ? e.Hospital.HospitalName
                        : null,

                    CrewId = e.CrewId,
                    DriverName = e.Crew != null
                        ? e.Crew.DriverName
                        : null,

                    ParamedicName = e.Crew != null
                        ? e.Crew.ParamedicName
                        : null,

                    EmergencyType = e.EmergencyType,
                    Description = e.Description,
                    Location = e.Location,
                    Latitude = e.Latitude,
                    Longitude = e.Longitude,
                    Priority = e.Priority,

                    Status = e.Status,
                    PendingReason = e.PendingReason,
                    CreatedAt = e.CreatedAt

                })
                .ToListAsync();

            return Ok(requests);
        }

        // GET: api/EmergencyRequest/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmergencyRequest(int id)
        {
            var request = await _context.EmergencyRequests
                .Where(e => e.RequestId == id && !e.IsDeleted)
                .Include(e => e.User)
                .Include(e => e.Hospital)
                .Include(e => e.Crew)
                .Select(e => new EmergencyRequestResponseDto
                {
                    RequestId = e.RequestId,

                    UserId = e.UserId,
                    UserName = e.User != null
                        ? e.User.Name
                        : null,

                    HospitalId = e.HospitalId,
                    HospitalName = e.Hospital != null
                        ? e.Hospital.HospitalName
                        : null,

                    CrewId = e.CrewId,
                    DriverName = e.Crew != null
                        ? e.Crew.DriverName
                        : null,

                    ParamedicName = e.Crew != null
                        ? e.Crew.ParamedicName
                        : null,

                    EmergencyType = e.EmergencyType,
                    Description = e.Description,
                    Location = e.Location,
                    Latitude = e.Latitude,
                    Longitude = e.Longitude,
                    Priority = e.Priority,
                    Status = e.Status,
                    PendingReason = e.PendingReason,
                    CreatedAt = e.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (request == null)
                return NotFound();

            return Ok(request);
        }


        [HttpPost("check-pending")]
        public async Task<IActionResult> CheckPendingEmergencyRequests()
        {
            var readyCount =
                await _pendingEmergencyAssignmentService
                    .CheckPendingRequestsAsync();

            return Ok(new
            {
                message = "Pending emergency requests checked successfully.",
                readyForAssignmentCount = readyCount
            });
        }

        // POST: api/EmergencyRequest
        [HttpPost]
        public async Task<IActionResult> CreateEmergencyRequest(
            EmergencyRequestCreateDto requestDto)
        {
            var request = new EmergencyRequest
            {
                UserId = requestDto.UserId,
                HospitalId = requestDto.HospitalId,
                EmergencyType = requestDto.EmergencyType,
                Description = requestDto.Description,
                Latitude = requestDto.Latitude,
                Longitude = requestDto.Longitude,
                Location = requestDto.Location,
                Priority = requestDto.Priority,
               

                Status = "Pending",

                CreatedAt = DateTime.Now,
                IsDeleted = false
            };


            // Find the nearest available crew
            var assignedCrew =
                await _smartCrewAssignmentService
                    .FindNearestAvailableCrewAsync(request);

            if (assignedCrew != null)
            {
                request.CrewId = assignedCrew.CrewId;
                request.Status = "Assigned";
                request.PendingReason = null;

                // Crew is no longer available for another emergency
                assignedCrew.AvailabilityStatus = "Busy";
            }
            else
            {
                request.Status = "Pending";
                request.PendingReason =
                    "No suitable crew currently available";
            }

            // Save emergency request
            _context.EmergencyRequests.Add(request);

            await _context.SaveChangesAsync();

            // Create first timeline entry
            var timeline = new EmergencyRequestTimeline
            {
                RequestId = request.RequestId,
                Status = "Requested",
                Description = "Emergency request created",
                CreatedAt = DateTime.Now
            };

            _context.EmergencyRequestTimelines.Add(timeline);

            await _context.SaveChangesAsync();

            // Create Assigned timeline if a crew was found
            if (assignedCrew != null)
            {
                var assignedTimeline = new EmergencyRequestTimeline
                {
                    RequestId = request.RequestId,
                    Status = "Assigned",
                    Description =
                        $"Emergency assigned to crew {assignedCrew.CrewId}",
                    CreatedAt = DateTime.Now
                };

                _context.EmergencyRequestTimelines.Add(assignedTimeline);

                await _context.SaveChangesAsync();
            }

            return CreatedAtAction(
                nameof(GetEmergencyRequest),
                new { id = request.RequestId },
                new EmergencyRequestResponseDto
                {
                    RequestId = request.RequestId,

                    UserId = request.UserId,
                    HospitalId = request.HospitalId,
                    CrewId = request.CrewId,

                    EmergencyType = request.EmergencyType,
                    Description = request.Description,
                    Location = request.Location,
                    Latitude = request.Latitude,
                    Longitude = request.Longitude,
                    Priority = request.Priority,
                    Status = request.Status,
                    PendingReason = request.PendingReason,
                    CreatedAt = request.CreatedAt
                }
            );
        }

       
          //-----------//

        [HttpPost("{id}/crew-response")]
        public async Task<IActionResult> CrewResponse(
    int id,
    EmergencyCrewResponseDto responseDto)
        {
            var request = await _context.EmergencyRequests
                .FirstOrDefaultAsync(e =>
                    e.RequestId == id &&
                    !e.IsDeleted);

            if (request == null)
            {
                return NotFound(new
                {
                    message = "Emergency request not found."
                });
            }

            if (request.Status != "Assigned")
            {
                return BadRequest(new
                {
                    message = "Crew response is allowed only for assigned requests."
                });
            }

            if (request.CrewId == null)
            {
                return BadRequest(new
                {
                    message = "No crew is assigned to this emergency request."
                });
            }

            if (!string.Equals(responseDto.Action, "Accept",
             StringComparison.OrdinalIgnoreCase)
              && !string.Equals(responseDto.Action, "Reject",
             StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    message = "Action must be Accept or Reject."
                });
            }

            if (string.Equals(
        responseDto.Action,
        "Reject",
        StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(responseDto.Reason))
                {
                    return BadRequest(new
                    {
                        message = "Rejection reason is required."
                    });
                }

                request.Status = "Pending";
                request.PendingReason = responseDto.Reason;
                request.ReadyForAssignment = false;

                var rejectedCrew = await _context.AmbulanceCrews
    .FirstOrDefaultAsync(c => c.CrewId == request.CrewId);

                if (rejectedCrew != null)
                {
                    rejectedCrew.AvailabilityStatus = "Available";
                }

                var rejectTimeline = new EmergencyRequestTimeline
                {
                    RequestId = request.RequestId,
                    Status = "Rejected",
                    Description =
                        $"Crew {request.CrewId} rejected the emergency request. Reason: {responseDto.Reason}",
                    CreatedAt = DateTime.Now
                };

                _context.EmergencyRequestTimelines.Add(rejectTimeline);

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Emergency request rejected by crew and returned to pending.",
                    requestId = request.RequestId,
                    status = request.Status,
                    pendingReason = request.PendingReason
                });
            }

            request.Status = "Dispatched";

            var timeline = new EmergencyRequestTimeline
            {
                RequestId = request.RequestId,
                Status = "Dispatched",
                Description =
                    $"Crew {request.CrewId} accepted the emergency request.",
                CreatedAt = DateTime.Now
            };

            _context.EmergencyRequestTimelines.Add(timeline);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Emergency request accepted by crew.",
                requestId = request.RequestId,
                crewId = request.CrewId,
                status = request.Status
            });
        }




        // PUT: api/EmergencyRequest/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmergencyRequest(
            int id,
            EmergencyRequestUpdateDto requestDto)
        {
            var request = await _context.EmergencyRequests
                .FirstOrDefaultAsync(e => e.RequestId == id && !e.IsDeleted);

            if (request == null)
                return NotFound();

            request.UserId = requestDto.UserId;
            request.HospitalId = requestDto.HospitalId;
            request.CrewId = requestDto.CrewId;
            request.EmergencyType = requestDto.EmergencyType;
            request.Description = requestDto.Description;
            request.Location = requestDto.Location;
            request.Priority = requestDto.Priority;
            request.Status = requestDto.Status;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/EmergencyRequest/{id}/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateEmergencyRequestStatus(
            int id,
            EmergencyRequestStatusUpdateDto statusDto)
        {
            var request = await _context.EmergencyRequests
                .FirstOrDefaultAsync(e => e.RequestId == id && !e.IsDeleted);

            if (request == null)
                return NotFound("Emergency request not found.");

            if (string.IsNullOrWhiteSpace(statusDto.Status))
                return BadRequest("Status is required.");

            var newStatus = statusDto.Status.Trim();

            var allowedStatuses = new[]
            {
        "Requested",
        "Assigned",
        "Dispatched",
        "On The Way",
        "Arrived",
        "Completed",
        "Cancelled"
    };

            if (!allowedStatuses.Contains(newStatus))
                return BadRequest("Invalid emergency status.");

            if (request.Status == "Cancelled")
                return BadRequest("Cancelled emergency request cannot be updated.");

            if (request.Status == "Completed")
                return BadRequest("Completed emergency request cannot be updated.");

            var validTransition = request.Status switch
            {
                "Pending" => newStatus == "Assigned" || newStatus == "Cancelled",
                "Requested" => newStatus == "Assigned" || newStatus == "Cancelled",
                "Assigned" => newStatus == "Dispatched" || newStatus == "Cancelled",
                "Dispatched" => newStatus == "On The Way" || newStatus == "Cancelled",
                "On The Way" => newStatus == "Arrived" || newStatus == "Cancelled",
                "Arrived" => newStatus == "Completed",
                _ => false
            };

            if (!validTransition)
            {
                return BadRequest(
                    $"Invalid status transition from '{request.Status}' to '{newStatus}'.");
            }

            request.Status = newStatus;

            // Feature 5.6:
            // When an emergency is completed, make the assigned crew available again.
            if (newStatus == "Completed" && request.CrewId != null)
            {
                var crew = await _context.AmbulanceCrews
                    .FirstOrDefaultAsync(c => c.CrewId == request.CrewId);

                if (crew != null)
                {
                    crew.AvailabilityStatus = "Available";
                }
            }

            var timeline = new EmergencyRequestTimeline
            {
                RequestId = request.RequestId,
                Status = newStatus,
                Description = statusDto.Description,
                CreatedAt = DateTime.Now
            };

            _context.EmergencyRequestTimelines.Add(timeline);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Emergency request status updated successfully.",
                requestId = request.RequestId,
                status = request.Status,
                description = statusDto.Description,
                updatedAt = timeline.CreatedAt
            });
        }



        // GET: api/EmergencyRequest/{id}/response-time
        [HttpGet("{id}/response-time")]
        public async Task<IActionResult> GetResponseTime(int id)
        {
            var request = await _context.EmergencyRequests
                .FirstOrDefaultAsync(e => e.RequestId == id && !e.IsDeleted);

            if (request == null)
                return NotFound("Emergency request not found.");

            var arrivedTimeline = await _context.EmergencyRequestTimelines
                .Where(t => t.RequestId == id && t.Status == "Arrived")
                .OrderBy(t => t.CreatedAt)
                .FirstOrDefaultAsync();

            if (arrivedTimeline == null)
                return BadRequest("Emergency request has not arrived yet.");

            var responseTime = arrivedTimeline.CreatedAt - request.CreatedAt;

            return Ok(new
            {
                requestId = request.RequestId,
                requestCreatedAt = request.CreatedAt,
                arrivedAt = arrivedTimeline.CreatedAt,
                responseTimeMinutes = Math.Round(responseTime.TotalMinutes, 2),
                responseTimeSeconds = Math.Round(responseTime.TotalSeconds, 2)
            });
        }


        // POST: api/EmergencyRequest/{id}/cancel
        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> CancelEmergencyRequest(
            int id,
            EmergencyRequestCancelDto cancelDto)
        {
            var request = await _context.EmergencyRequests
                .FirstOrDefaultAsync(e => e.RequestId == id && !e.IsDeleted);

            if (request == null)
                return NotFound();

            if (request.Status == "Cancelled")
                return BadRequest("Emergency request is already cancelled.");

            if (request.Status == "Completed")
                return BadRequest("Completed emergency request cannot be cancelled.");

            if (string.IsNullOrWhiteSpace(cancelDto.CancellationReason))
                return BadRequest("Cancellation reason is required.");

            request.Status = "Cancelled";
            request.CancellationReason = cancelDto.CancellationReason;
            request.CancelledAt = DateTime.Now;

            var timeline = new EmergencyRequestTimeline
            {
                RequestId = request.RequestId,
                Status = "Cancelled",
                Description = cancelDto.CancellationReason,
                CreatedAt = DateTime.Now
            };

            _context.EmergencyRequestTimelines.Add(timeline);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Emergency request cancelled successfully.",
                requestId = request.RequestId,
                status = request.Status,
                cancellationReason = request.CancellationReason,
                cancelledAt = request.CancelledAt
            });
        }


        // DELETE: api/EmergencyRequest/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmergencyRequest(int id)
        {
            var request = await _context.EmergencyRequests
                .FirstOrDefaultAsync(e => e.RequestId == id && !e.IsDeleted);

            if (request == null)
                return NotFound();

            request.IsDeleted = true;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
