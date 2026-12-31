using inovasyapitest.Models.Identity;
using inovasyapitest.Models.Masterdata;
using Microsoft.EntityFrameworkCore;

namespace inovasyapitest.Models
{
    public class AzPosDBContext : DbContext
    {
        public AzPosDBContext(DbContextOptions<AzPosDBContext> options) : base(options) { }

        public DbSet<UserModel> User { get; set; }
        public DbSet<RoleModel> Role { get; set; }
        public DbSet<RoleModulModel> RoleModul { get; set; }
        public DbSet<UserRoleModel> UserRole { get; set; }
        public DbSet<UserTokenLoginModel> UserTokenLogin { get; set; }

        public DbSet<TenantModel> Tenant { get; set; }
        public DbSet<TenantConfigModel> TenantConfig { get; set; }
    }
}