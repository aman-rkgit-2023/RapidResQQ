namespace RapidResQ.API.DTOs
{
    public class EmergencyRequestCreateDto
    {
        public int UserId { get; set; }

        public int? HospitalId { get; set; }

        public int? CrewId { get; set; }

        public string EmergencyType { get; set; } = string.Empty;

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string? Description { get; set; }

        public string Location { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;
    }
}