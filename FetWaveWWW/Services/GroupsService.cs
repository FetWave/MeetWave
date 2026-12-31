using MeetWave.Data;
using MeetWave.Data.DTOs.Groups;
using Microsoft.EntityFrameworkCore;

namespace MeetWave.Services
{
    public class GroupsService(MeetWaveContext context)
    {
        public async Task<IEnumerable<Group>> GetTop10Groups()
            => await context.Groups.Take(10).ToListAsync();
        public async Task<Group?> CreateGroup(Guid creatorId, string name, bool? isPrivate = false)
        {
            Group group;
            await using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                group = (await context.Groups.AddAsync(new()
                {
                    CreatedUserId = creatorId.ToString(),
                    Name = name,
                    Private = isPrivate ?? false
                })).Entity;

                await context.SaveChangesAsync();

                var role = (await context.GroupRoles.AddAsync(new()
                {
                    RoleName = "Owner",
                    Priority = 0,
                    GroupId = group.Id
                })).Entity;

                await context.SaveChangesAsync();

                var permission = (await context.GroupRolesPermissions.AddAsync(new()
                {
                    GroupRoleId = role.Id,
                    Permission = Permission.All,
                })).Entity; 
                
                await context.SaveChangesAsync();

                var gu = (await context.GroupUsers.AddAsync(new()
                {
                    GroupId = group.Id,
                    UserId = creatorId.ToString(),
                    Approved = true
                })).Entity;

                await context.SaveChangesAsync();

                await context.GroupUserRoles.AddAsync(new()
                {
                    GroupUserId = gu.Id,
                    RoleId = role.Id,
                    GrantedByUserId = creatorId.ToString()
                });

                await context.SaveChangesAsync();

            }
            catch
            {
                return default;
            }
            
            await transaction.CommitAsync();
            return await context.Groups.FirstOrDefaultAsync(g => g.Id == group.Id);
        }
    }
}
