using MeetWave.Data.DTOs.Events;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MeetWave.Data.DTOs.Messages
{
    public class ScheduledMessage : BaseMessage
    {
        public required string SenderId { get; set; }

        public string? RecipientsGuidCSV { get; set; }


        [ForeignKey(nameof(SenderId))]
        public virtual IdentityUser? Sender { get; set; }
    }
}
