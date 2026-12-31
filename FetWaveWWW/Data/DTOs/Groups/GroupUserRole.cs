using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MeetWave.Data.DTOs.Groups
{
    [PrimaryKey(nameof(GroupUserId), nameof(RoleId))]
    public class GroupUserRole
    {
        public required int GroupUserId { get; set; }
        public required int RoleId { get; set; }

        public required string GrantedByUserId { get; set; }


        [ForeignKey(nameof(GrantedByUserId))]
        public virtual IdentityUser? GrantedByUser { get; set; }
    }
}
