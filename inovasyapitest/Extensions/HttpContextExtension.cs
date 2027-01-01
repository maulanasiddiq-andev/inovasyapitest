using System.Security.Claims;

namespace inovasyapitest.Extensions
{
    public static class HttpContextExtension
    {
        public static Tuple<string, string> GetUserAndTenantId(this HttpContext httpContext)
        {
            string? userId = GetUserId(httpContext);
            string? tenantId = GetTenantId(httpContext);

            return new Tuple<string, string>(item1: userId ?? "", item2: tenantId ?? "");
        }

        public static string? GetUserId(this HttpContext httpContext)
        {
            if (httpContext != null)
            {
                return httpContext.User.Claims.SingleOrDefault(a => a.Type == ClaimTypes.Name)?.Value;
            }

            return null;
        }

        /// <summary>
        /// Return User Tenant Id or Selected Tenant Id
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        public static string? GetTenantId(this HttpContext httpContext)
        {
            if (httpContext != null)
            {
                return httpContext.User.Claims.SingleOrDefault(a => a.Type == ClaimTypes.Sid)?.Value;
            }

            return null;
        }

        public static int GetTenantUniqNumber(this HttpContext httpContext)
        {
            if (httpContext != null)
            {
                string? tenantNumbers = httpContext.User.Claims.SingleOrDefault(a => a.Type == ClaimTypes.GroupSid)?.Value;
                return Convert.ToInt16(tenantNumbers);
            }

            return 0;
        }

        public static List<string>? GetRoles(this HttpContext httpContext)
        {
            if (httpContext != null)
            {
                var roles = httpContext.User.Claims
                    .Where(a => a.Type == ClaimTypes.Role)?
                    .Select(a => a.Value)
                    .ToList();

                return roles;
            }

            return null;
        }

        public static string? GetBearerToken(this HttpContext httpContext)
        {
            if (httpContext != null)
            {
                var authorization = httpContext.Request.Headers["Authorization"].ToString();

                string token = "";

                if (authorization.StartsWith("Bearer"))
                {
                    token = authorization["Bearer ".Length..].Trim();
                }

                return token;
            }

            return null;
        }

    }
}