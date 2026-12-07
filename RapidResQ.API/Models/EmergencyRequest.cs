using System.ComponentModel.DataAnnotations;

namespace RapidResQ.API.Models
{
    public class EmergencyRequest
    {
        [Key]
        public int RequestId { get; set; }

        public int UserId { get; set; }
        public int? HospitalId { get; set; }
        public int? CrewId { get; set; }

        public User User { get; set; } = null!;
        public Hospital? Hospital { get; set; }
        public AmbulanceCrew? Crew { get; set; }
        public string EmergencyType { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Location { get; set; } = string.Empty;

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";

        public string? PendingReason { get; set; }

        public bool ReadyForAssignment { get; set; } = false;
        public DateTime CreatedAt { get; set; }

        public bool IsDeleted { get; set; } = false;

        public string? CancellationReason { get; set; }

        public DateTime? CancelledAt { get; set; }

    }
}