using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MeetWave.Data.DTOs.Groups
{
    public enum Permission
    {
        All,
        ChangeGroupName,
        ChangeGroupDescription,
        ChangeGroupRegion,
        ChangeGroupPrivacy,
        ApproveMembers,
        BanMembers,
        TimeOutMembers,
        Anouncements,
        DeletePosts,
        CreatePosts,
        ReplyToPosts
    }

    [PrimaryKey(nameof(GroupRoleId), nameof(Permission))]
    public class GroupRolePermission
    {
        public int GroupRoleId { get; set; }
        public Permission Permission { get; set; }

        public virtual GroupRole Role { get; set; }
    }
}
