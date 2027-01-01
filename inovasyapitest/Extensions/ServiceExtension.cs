using inovasyapitest.Repositories.Akuntansi;
using inovasyapitest.Repositories.Identity;
using inovasyapitest.Repositories.Masterdata;
using inovasyapitest.Repositories.Subscription;

namespace inovasyapitest.Extensions
{
    public static class ServiceExtensions
    {
        public static void RegisterRepositories(this IServiceCollection collection)
        {
            //Add other repositories
            #region MasterData
            collection.AddTransient<TenantRepository>();
            collection.AddTransient<PelangganRepository>();
            #endregion

            #region Identity
            collection.AddTransient<UserRepository>();
            collection.AddTransient<UserRoleRepository>();
            collection.AddTransient<RoleRepository>();
            collection.AddTransient<UserTokenLoginRepository>();
            #endregion

            #region Akuntansi
            collection.AddTransient<AkunRepository>();
            #endregion

            #region Subscription
            collection.AddTransient<TenantSubscriptionRepository>();
            #endregion
        }
    }
}