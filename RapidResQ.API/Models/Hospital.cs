namespace RapidResQ.API.Models
{
    public class Hospital
    {
        public int HospitalId { get; set; }

        public string HospitalName { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string AvailabilityStatus { get; set; } = "Available";

        public ICollection<EmergencyRequest> EmergencyRequests { get; set; } = new List<EmergencyRequest>();
    }
}