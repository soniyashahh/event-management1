using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required] public string Name { get; set; } = string.Empty;
        [Required] public string Location { get; set; } = string.Empty;
        [Required] public DateTime StartTime { get; set; }
        [Required] public DateTime EndTime { get; set; }
        [Required] public int MaxCapacity { get; set; }

        public ICollection<Attendee> Attendees { get; set; } = new List<Attendee>();
    }
}
