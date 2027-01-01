using inovasyapitest.Attributes;
using inovasyapitest.Constants;
using inovasyapitest.Constants.Subscription;
using inovasyapitest.Dtos.Requests;
using inovasyapitest.Dtos.Response;
using inovasyapitest.Exceptions;
using inovasyapitest.Repositories.Akuntansi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace inovasyapitest.Controllers.Akuntansi
{
    [ApiController]
    [Route("api/v1/akuntansi/[controller]/")]
    [Authorize]
    [TokenValidation]
    [RequireFeature(FeatureConstant.Akun)]
    public class AkunController
    {
        private readonly AkunRepository akunRepository;
        public AkunController(
            AkunRepository akunRepository
        )
        {
            this.akunRepository = akunRepository;
        }

        [Route("search")]
        [HttpGet]
        public async Task<BaseResponse> SearchSortFilterPagingAsync([FromQuery] AkunSearchFilterDto searchSortFilter)
        {
            try
            {
                if (searchSortFilter is null)
                    throw new KnownException(ErrorMessageConstant.MethodParameterNull);

                var listAkun = await akunRepository.SearchSortFilterPagingAsync(searchSortFilter);

                return new BaseResponse(true, listAkun);
            }
            catch (KnownException ex)
            {
                // if (ex.IsSaveToLog)
                // {
                //     activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId(), searchSortFilter.ConvertToJson());
                // }

                return new BaseResponse(false, ex.Message);
            }
            catch (Exception)
            {
                // activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId(), searchSortFilter.ConvertToJson());

                return new BaseResponse(false, ErrorMessageConstant.UnknowException);
            }
        }
    }
}