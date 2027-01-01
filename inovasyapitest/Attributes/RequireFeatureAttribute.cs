using inovasyapitest.Dtos.Response;
using inovasyapitest.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace inovasyapitest.Attributes
{
    /// <summary>
    /// Allows the request if the subscription has ANY of the listed features.
    /// Stack several attributes to require ALL of them.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class RequireFeatureAttribute(params string[] features) : Attribute, IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var tenantId = context.HttpContext.User.FindFirst("TenantId")?.Value;

            if (tenantId is not null)
            {
                var service = context.HttpContext.RequestServices.GetRequiredService<SubscriptionFeatureService>();
                var owned = await service.GetFeaturesAsync(tenantId);

                var matched = features.Any(f =>
                {
                    var idx = f.IndexOf('_');
                    var featureName = idx >= 0 ? f[(idx + 1)..] : f;
                    return owned.Contains(featureName);
                });

                if (matched) return;
            }

            context.Result = new ObjectResult(new BaseResponse(false, "Fitur tidak tersedia pada paket langganan Anda"))
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }
}