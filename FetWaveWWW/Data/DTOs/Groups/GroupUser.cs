using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MeetWave.Data.DTOs.Groups
{
    public class GroupUser
    {
        [Key]
        public int Id { get; set; }
        public required int GroupId { get; set; }
        public required string UserId { get; set; }

        public bool Approved { get; set; }
        public bool Banned { get; set; }
        public DateTime? TimeOutUntil { get; set; }

        [ForeignKey(nameof(GroupId))]
        public virtual Group Group { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual IdentityUser User { get; set; }
    }
}
