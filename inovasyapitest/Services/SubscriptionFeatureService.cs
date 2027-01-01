using inovasyapitest.Repositories.Subscription;
using Microsoft.Extensions.Caching.Memory;

namespace inovasyapitest.Services
{
    public class SubscriptionFeatureService(TenantSubscriptionRepository repository, IMemoryCache cache)
    {
        public async Task<HashSet<string>> GetFeaturesAsync(string tenantId, bool forceRefresh = false)
        {
            var key = $"features:{tenantId}";
            if (forceRefresh) cache.Remove(key);

            var features = await cache.GetOrCreateAsync(key, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2);

                var subscription = await repository.FindCurrentAsync(tenantId);
                var list = subscription is null
                    ? new List<string>()
                    : await repository.FindFeaturesByPlanIdAsync(subscription.SubscriptionPlanId);

                return new HashSet<string>(list, StringComparer.OrdinalIgnoreCase);
            });

            return features!;
        }
    }
}