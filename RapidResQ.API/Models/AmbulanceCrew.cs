using System.ComponentModel.DataAnnotations;

namespace RapidResQ.API.Models
{
    public class AmbulanceCrew
    {
        [Key]
        public int CrewId { get; set; }

        public string DriverName { get; set; } = string.Empty;

        public string ParamedicName { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string AmbulanceNumber { get; set; } = string.Empty;

        public string AvailabilityStatus { get; set; } = "Available";

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public ICollection<EmergencyRequest> EmergencyRequests { get; set; }
    }
}