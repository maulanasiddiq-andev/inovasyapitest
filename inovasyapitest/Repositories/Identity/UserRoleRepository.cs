using inovasyapitest.Models;
using Microsoft.EntityFrameworkCore;

namespace inovasyapitest.Repositories.Identity
{
    public class UserRoleRepository
    {
        private readonly AzPosDBContext dbContext;
        public UserRoleRepository(
            AzPosDBContext dbContext
        )
        {
            this.dbContext = dbContext;
        }
        
        public async Task<List<string>> FindRoleNamesByUserIdAsync(string userId)
        {
            List<string> userRoles = await dbContext.UserRole
                .Where(a => a.UserId.Equals(userId))
                .Select(a => a.Rolename)
                .ToListAsync();

            return userRoles;
        }

        public async Task<List<string>> FindRoleIdsByUserIdAsync(string userId)
        {
            List<string> userRoles = await dbContext.UserRole
                .Where(a => a.UserId.Equals(userId))
                .Select(a => a.RoleId)
                .ToListAsync();

            return userRoles;
        } 
    }
}