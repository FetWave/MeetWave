using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MeetWave.Data.DTOs.Groups
{
    public class GroupRole
    {
        [Key]
        public int Id { get; set; }
        public int GroupId { get; set; }
        public required string RoleName { get; set; }

        public int Priority { get; set; }

        public virtual ICollection<GroupRolePermission>? Permissions { get; set; }
        [ForeignKey(nameof(GroupId))]
        public virtual Group? Group {  get; set; }
    }
}
