namespace RapidResQ.API.DTOs
{
    public class EmergencyRequestStatusUpdateDto
    {
        public string Status { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}