using inovasyapitest.Constants;
using inovasyapitest.Dtos.Masterdata;
using inovasyapitest.Models;
using inovasyapitest.Models.Masterdata;
using inovasyapitest.Repositories.Identity;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

namespace inovasyapitest.Repositories.Masterdata
{
    public class TenantRepository
    {
        private readonly AzPosDBContext dbContext;
        private readonly UserRepository userRepository;
        private readonly IMapper imapper;
        public TenantRepository(
            AzPosDBContext dbContext,
            UserRepository userRepository,
            IMapper imapper
        )
        {
            this.dbContext = dbContext;
            this.userRepository = userRepository;
            this.imapper = imapper;
        }
        
        public async Task<TenantModel?> FindActiveByIdAsync(string id)
        {
            TenantModel? tenant = await dbContext.Tenant.SingleOrDefaultAsync(a => a.RecordStatus.Equals(RecordStatusConstant.Active) && a.TenantId.Equals(id));

            return tenant;
        }    

        public async Task<TenantDto> FindByIdWithTenantConfigAsync(string tenantId)
        {
            TenantModel? tenant = await dbContext.Tenant.SingleOrDefaultAsync(a => a.TenantId.Equals(tenantId));
            var tenantDto = imapper.Map<TenantDto>(tenant);

            if (!string.IsNullOrEmpty(tenant?.Timezone))
            {
                var timezoneinfo = TimeZoneInfo.FindSystemTimeZoneById(tenant.Timezone);

                tenantDto.TimezoneName = timezoneinfo.DisplayName;
            }

            TenantConfigModel? tenantConfig = await FindTenantConfigByTenantIdAsync(tenantId);

            if (tenantConfig != null)
            {
                tenantDto.BotUserId = tenantConfig.BotUserId;
                tenantDto.UkuranKertasAlamatPengiriman = tenantConfig.UkuranKertasAlamatPengiriman;
                tenantDto.UkuranKertasInvoicePenjualan = tenantConfig.UkuranKertasInvoicePenjualan;
                tenantDto.UkuranKertasLabelPengiriman = tenantConfig.UkuranKertasLabelPengiriman;
                tenantDto.UkuranKertasPesananPenjualan = tenantConfig.UkuranKertasPesananPenjualan;

                if (!string.IsNullOrEmpty(tenantConfig.BotUserId))
                {
                    var user = await userRepository.FindByIdAsync(tenantConfig.BotUserId);

                    tenantDto.BotUsername = user?.Nama;
                }
            }

            return tenantDto;
        }    

        public async Task<TenantConfigModel?> FindTenantConfigByTenantIdAsync(string tenantId)
        {
            TenantConfigModel? tenantConfig = await dbContext.TenantConfig
            .Where(a => a.RecordStatus.Equals(RecordStatusConstant.Active) && a.TenantId.Equals(tenantId))
            .FirstOrDefaultAsync();

            return tenantConfig;
        }
    }
}