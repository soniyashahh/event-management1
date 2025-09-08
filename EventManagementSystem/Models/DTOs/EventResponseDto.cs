namespace Api.Models.DTOs
{
    public class EventResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int MaxCapacity { get; set; }
        public List<AttendeeResponseDto> Attendees { get; set; } = new List<AttendeeResponseDto>();
    }
}
