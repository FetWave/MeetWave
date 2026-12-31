using MeetWave.Data.DTOs.Events;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace MeetWave.Data.DTOs.Email
{
    public enum EventEmailRecipientFilter
    {
        All,
        Paid,
        Attended
    }
    public enum EmailDomain
    {
        General,
        Event
    }
    public class ScheduledEmail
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
        public string? RecipientsCSV { get; set; }

        public int? CalendarEventId { get; set; }
        public EventEmailRecipientFilter? EventRecipientFilter { get; set; }
        public EmailDomain? EmailDomain { get; set; }


        [ForeignKey(nameof(CalendarEventId))]
        public virtual CalendarEvent? Event { get; set; }
    }
}
