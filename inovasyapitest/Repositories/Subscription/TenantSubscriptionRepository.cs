using inovasyapitest.Constants;
using inovasyapitest.Models;
using inovasyapitest.Models.Subscription;
using Microsoft.EntityFrameworkCore;

namespace inovasyapitest.Repositories.Subscription
{
    public class TenantSubscriptionRepository
    {
        private readonly AzposAdminDBContext dBContext;
        public TenantSubscriptionRepository(
            AzposAdminDBContext dBContext
        )
        {
            this.dBContext = dBContext;
        }

        public async Task<TenantSubscriptionModel?> FindTenantSubscriptionByTenantIdAsync(string tenantId)
        {
            TenantSubscriptionModel? tenantSubscription = await dBContext.TenantSubscription
            .Where(a => a.RecordStatus.Equals(RecordStatusConstant.Active) && a.TenantId.Equals(tenantId))
            .FirstOrDefaultAsync();

            return tenantSubscription;
        }

        public async Task<TenantSubscriptionModel?> FindCurrentAsync(string tenantId)
        {
            var now = DateTime.UtcNow;
            return await dBContext.TenantSubscription
                .Where(a => a.RecordStatus == RecordStatusConstant.Active
                    && a.TenantId == tenantId
                    && a.ActiveFromDate <= now
                    && a.ActiveUntilDate >= now)
                .OrderByDescending(a => a.ActiveUntilDate)
                .FirstOrDefaultAsync();
        }

        public async Task<List<string>> FindFeaturesByPlanIdAsync(string planId) =>
            await dBContext.SubscriptionFeature
                .Where(a => a.RecordStatus == RecordStatusConstant.Active && a.SubscriptionPlanId == planId)
                .Select(a => a.Feature)
                .ToListAsync();
    }
}