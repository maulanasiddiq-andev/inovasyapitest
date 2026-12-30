using inovasyapitest.Constants;
using inovasyapitest.Models;
using inovasyapitest.Models.Masterdata;
using Microsoft.EntityFrameworkCore;

namespace inovasyapitest.Repositories.Masterdata
{
    public class TenantRepository
    {
        private readonly AzPosDBContext dbContext;
        public TenantRepository(
            AzPosDBContext dbContext
        )
        {
            this.dbContext = dbContext;
        }
        
        public async Task<TenantModel?> FindActiveByIdAsync(string id)
        {
            TenantModel? tenant = await dbContext.Tenant.SingleOrDefaultAsync(a => a.RecordStatus.Equals(RecordStatusConstant.Active) && a.TenantId.Equals(id));

            return tenant;
        }        
    }
}