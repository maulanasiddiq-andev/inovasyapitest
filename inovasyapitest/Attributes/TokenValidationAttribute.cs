using System.Security.Claims;
using inovasyapitest.Models;
using inovasyapitest.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace inovasyapitest.Attributes
{
    /// <summary>
    /// For token validation, placed after [Authorize] attribute
    /// </summary>
    public sealed class TokenValidationAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext authorizationFilterContext)
        {
            if (authorizationFilterContext is null)
            {
                throw new ArgumentNullException(nameof(authorizationFilterContext));
            }

            var context = authorizationFilterContext.HttpContext;
            var dbContext = context.RequestServices.GetService<AzPosDBContext>();

            if (context.User.Identity?.IsAuthenticated == true)
            {
                string? userId = context.User.FindFirst(ClaimTypes.Name)?.Value;

                if (userId is null)
                {
                    await context.ChallengeAsync();
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    authorizationFilterContext.Result = new StatusCodeResult(StatusCodes.Status401Unauthorized);
                    return;
                }

                var authService = new AuthorizationServices(dbContext);

                if (context.Request.Headers.TryGetValue("Authorization", out var authHeader)
                    && authHeader[0]?.StartsWith("Bearer ") == true)
                {
                    var token = authHeader[0]!.Substring("Bearer ".Length);
                    var validateToken = await authService.ValidateTokenAsync(userId, token);

                    if (validateToken is null || validateToken.IsAllowAccess != true)
                    {
                        await context.ChallengeAsync();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        authorizationFilterContext.Result = new StatusCodeResult(StatusCodes.Status401Unauthorized);
                        return;
                    }
                }
            }
        }
    }
}