using System.ComponentModel.DataAnnotations;

namespace RapidResQ.API.Models
{
    public class EmergencyRequestTimeline
    {
        [Key]
        public int TimelineId { get; set; }

        public int RequestId { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public EmergencyRequest? EmergencyRequest { get; set; }
    }
}