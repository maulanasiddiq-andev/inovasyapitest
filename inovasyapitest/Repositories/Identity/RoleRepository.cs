using inovasyapitest.Constants;
using inovasyapitest.Models;
using Microsoft.EntityFrameworkCore;

namespace inovasyapitest.Repositories.Identity
{
    public class RoleRepository
    {
        private readonly AzPosDBContext dBContext;
        public RoleRepository(
            AzPosDBContext dBContext
        )
        {
            this.dBContext = dBContext;
        }

        public async Task<List<string>> GetRoleModulNameByRoleIds(List<string> roleIds, string tenantId)
        {
            List<string> assignendRoleModuls = await dBContext.RoleModul
                .Where(a => a.RecordStatus.Equals(RecordStatusConstant.Active)
                    && a.TenantId.Equals(tenantId)
                    && roleIds.Contains(a.RoleId))
                .OrderBy(a => a.GroupModul).ThenBy(a => a.Group).ThenBy(a => a.Modul)
                .Select(a => a.Name)
                .ToListAsync();

            return assignendRoleModuls;
        }        
    }
}