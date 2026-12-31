using MeetWave.Data.DTOs.Events;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MeetWave.Data.DTOs
{
    public enum EventRecipientFilter
    {
        All,
        Paid,
        Attended
    }
    public enum Domain
    {
        General,
        Event
    }
    public abstract class BaseMessage
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public DateTime SendAtDateTime { get; set; } = DateTime.UtcNow;
        public bool? Success { get; set; }
        public int AttemptCount { get; set; } = 0;
        [Required]
        public required string Subject { get; set; }
        [Required]
        public required string Body { get; set; }

        public int? CalendarEventId { get; set; }
        public EventRecipientFilter? EventRecipientFilter { get; set; }
        public Domain? Domain { get; set; }


        [ForeignKey(nameof(CalendarEventId))]
        public virtual CalendarEvent? Event { get; set; }
    }
}