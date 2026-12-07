using Microsoft.EntityFrameworkCore;
using RapidResQ.API.Data;

namespace RapidResQ.API.Services
{
    public class PendingEmergencyAssignmentService
    {
        private readonly RapidResQDbContext _context;
        private readonly SmartCrewAssignmentService _smartCrewAssignmentService;

        public PendingEmergencyAssignmentService(
            RapidResQDbContext context,
            SmartCrewAssignmentService smartCrewAssignmentService)
        {
            _context = context;
            _smartCrewAssignmentService = smartCrewAssignmentService;
        }

        public async Task<int> CheckPendingRequestsAsync()
        {
            var pendingRequests = await _context.EmergencyRequests
                .Where(e =>
                    !e.IsDeleted &&
                    e.Status == "Pending" &&
                    !e.ReadyForAssignment)
                .ToListAsync();

            int readyCount = 0;

            foreach (var request in pendingRequests)
            {
                var suitableCrew =
                    await _smartCrewAssignmentService
                        .FindNearestAvailableCrewAsync(request);

                if (suitableCrew != null)
                {
                    request.ReadyForAssignment = true;

                    readyCount++;
                }
            }

            if (readyCount > 0)
            {
                await _context.SaveChangesAsync();
            }

            return readyCount;
        }
    }
}