using inovasyapitest.Attributes;
using inovasyapitest.Constants;
using inovasyapitest.Constants.Subscription;
using inovasyapitest.Dtos.Requests;
using inovasyapitest.Dtos.Response;
using inovasyapitest.Exceptions;
using inovasyapitest.Repositories.Masterdata;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace inovasyapitest.Controllers.Masterdata
{
    [ApiController]
    [Route("api/v1/masterdata/[controller]")]
    [Authorize]
    [TokenValidation]
    [RequireFeature(FeatureConstant.DataPelanggan)]
    public class PelangganController : ControllerBase
    {
        private readonly PelangganRepository pelangganRepository;
        public PelangganController(
            PelangganRepository pelangganRepository
        )
        {
            this.pelangganRepository = pelangganRepository;
        }

        [Route("search")]
        [HttpGet]
        public async Task<BaseResponse> SearchSortFilterPagingPostAsync([FromQuery] PelangganSearchSortFilterPagingDto searchSortFilter)
        {
            try
            {
                if (searchSortFilter is null)
                    throw new KnownException(ErrorMessageConstant.MethodParameterNull);

                var listPelanggan = await pelangganRepository.SearchSortFilterPagingAsync(searchSortFilter);

                return new BaseResponse(true, listPelanggan);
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