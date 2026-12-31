using MeetWave.Data.DTOs.Events;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MeetWave.Data.DTOs.Groups
{
    public class Group
    {
        [Key]
        public int Id { get; set; }

        public Guid UniqueId { get; set; } = Guid.NewGuid();

        public string CreatedUserId { get; set; }
        public DateTime CreatedTS { get; set; } = DateTime.UtcNow;

        public required string Name { get; set; }
        public string Description { get; set; } = string.Empty;
        public int? RegionId { get; set; }

        public bool Private { get; set; } = false;


        [ForeignKey(nameof(CreatedUserId))]
        public virtual IdentityUser User { get; set; }
        [ForeignKey(nameof(RegionId))]
        public virtual Region? Region { get; set; }

        public virtual ICollection<GroupRole>? Roles { get; set; }
        public virtual ICollection<GroupUser>? Members { get; set; }
    }
}
