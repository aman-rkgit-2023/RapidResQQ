namespace RapidResQ.API.DTOs
{
    public class EmergencyRequestResponseDto
    {
        public int RequestId { get; set; }

        public int UserId { get; set; }

        public string? UserName { get; set; }

        public int? HospitalId { get; set; }

        public string? HospitalName { get; set; }

        public int? CrewId { get; set; }

        public string? DriverName { get; set; }

        public string? ParamedicName { get; set; }

        public string EmergencyType { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string Location { get; set; } = string.Empty;

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string Priority { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public string? PendingReason { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}