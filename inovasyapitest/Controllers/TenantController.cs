using inovasyapitest.Attributes;
using inovasyapitest.Constants;
using inovasyapitest.Dtos.Masterdata;
using inovasyapitest.Dtos.Response;
using inovasyapitest.Exceptions;
using inovasyapitest.Extensions;
using inovasyapitest.Repositories.Masterdata;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace inovasyapitest.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    [TokenValidation]
    public class TenantController : ControllerBase
    {
        private readonly TenantRepository tenantRepository;
        public TenantController(
            TenantRepository tenantRepository
        )
        {
            this.tenantRepository = tenantRepository;
        }

        [HttpGet("getlogin")]
        public async Task<BaseResponse> GetLoginTenantAsync()
        {
            try
            {
                string tenantId = this.GetTenantId();

                if (string.IsNullOrEmpty(tenantId))
                    throw new KnownException(ErrorMessageConstant.MethodParameterNull);

                TenantDto tenant = await tenantRepository.FindByIdWithTenantConfigAsync(tenantId);

                if (tenant is null)
                    throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Tenant"));

                return new BaseResponse(true, tenant);
            }
            catch (KnownException ex)
            {
                if (ex.IsSaveToLog)
                {
                    // activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId());
                }

                return new BaseResponse(false, ex.Message);
            }
            catch (Exception)
            {
                // activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId());

                return new BaseResponse(false, ErrorMessageConstant.UnknowException);
            }
        }        
    }
}