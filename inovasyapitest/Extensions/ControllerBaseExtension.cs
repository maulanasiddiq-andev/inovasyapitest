using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace inovasyapitest.Extensions
{
    public static class ControllerBaseExtension
    {
        public static string GetTenantId(this ControllerBase controllerBase)
        {
            ControllerContext controllerContext = controllerBase.ControllerContext;
            string tenantId = "";

            if (controllerBase != null && controllerBase.Request.HttpContext != null)
            {
                string? tenantIdFromRequest = controllerBase.Request.HttpContext.User.Claims.SingleOrDefault(a => a.Type == ClaimTypes.Sid)?.Value;

                tenantId = tenantIdFromRequest ?? "NoTenantLoginUser";
            }

            return tenantId;
        }        
    }
}