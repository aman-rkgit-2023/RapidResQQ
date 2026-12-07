using Microsoft.EntityFrameworkCore;
using RapidResQ.API.Data;
using RapidResQ.API.Models;

namespace RapidResQ.API.Services
{
    public class SmartCrewAssignmentService
    {
        private readonly RapidResQDbContext _context;
        private readonly IDistanceCalculationService _distanceService;

        public SmartCrewAssignmentService(
            RapidResQDbContext context,
            IDistanceCalculationService distanceService)
        {
            _context = context;
            _distanceService = distanceService;
        }

        public async Task<AmbulanceCrew?> FindNearestAvailableCrewAsync(
            EmergencyRequest emergencyRequest)
        {
            var availableCrews = await _context.AmbulanceCrews
                .Where(c =>
                    c.AvailabilityStatus == "Available" &&
                    c.Latitude != null &&
                    c.Longitude != null)
                .ToListAsync();

            if (!availableCrews.Any())
            {
                return null;
            }

            if (emergencyRequest.Latitude == null ||
                emergencyRequest.Longitude == null)
            {
                return null;
            }

            var nearestCrew = availableCrews
                .OrderBy(c =>
                    _distanceService.CalculateDistanceInKm(
                        (double)emergencyRequest.Latitude.Value,
                        (double)emergencyRequest.Longitude.Value,
                        (double)c.Latitude!.Value,
                        (double)c.Longitude!.Value))
                .FirstOrDefault();

            return nearestCrew;
        }
    }
}