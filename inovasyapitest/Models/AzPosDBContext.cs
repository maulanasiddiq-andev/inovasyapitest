using inovasyapitest.Models.Akuntansi;
using inovasyapitest.Models.Identity;
using inovasyapitest.Models.Masterdata;
using Microsoft.EntityFrameworkCore;

namespace inovasyapitest.Models
{
    public class AzPosDBContext : DbContext
    {
        public AzPosDBContext(DbContextOptions<AzPosDBContext> options) : base(options) { }

        #region Identity
        public DbSet<UserModel> User { get; set; }
        public DbSet<RoleModel> Role { get; set; }
        public DbSet<RoleModulModel> RoleModul { get; set; }
        public DbSet<UserRoleModel> UserRole { get; set; }
        public DbSet<UserTokenLoginModel> UserTokenLogin { get; set; }
        #endregion

        #region Masterdata
        public DbSet<TenantModel> Tenant { get; set; }
        public DbSet<TenantConfigModel> TenantConfig { get; set; }
        public DbSet<GroupPelangganModel> GroupPelanggan { get; set; }
        public DbSet<GudangModel> Gudang { get; set; }
        public DbSet<JabatanModel> Jabatan { get; set; }
        public DbSet<KaryawanModel> Karyawan { get; set; }
        public DbSet<PelangganModel> Pelanggan { get; set; }
        public DbSet<TipePelangganModel> TipePelanggan { get; set; }
        public DbSet<WilayahModel> Wilayah { get; set; }
        #endregion

        #region Akuntansi
        public DbSet<AkunModel> Akun { get; set; }
        public DbSet<JenisAkunModel> JenisAkun { get; set; }
        public DbSet<KategoriAkunModel> KategoriAkun { get; set; }
        public DbSet<PajakModel> Pajak { get; set; }
        public DbSet<CoaModel> Coa { get; set; }
        #endregion
    }
}