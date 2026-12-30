using inovasyapitest.Repositories.Identity;
using inovasyapitest.Repositories.Masterdata;

namespace inovasyapitest.Extensions
{
    public static class ServiceExtensions
    {
        public static void RegisterRepositories(this IServiceCollection collection)
        {
            //Add other repositories
            #region MasterData
            collection.AddTransient<TenantRepository>();
            #endregion

            #region Identity
            collection.AddTransient<UserRepository>();
            collection.AddTransient<UserRoleRepository>();
            collection.AddTransient<RoleRepository>();
            collection.AddTransient<UserTokenLoginRepository>();
            #endregion
        }
    }
}