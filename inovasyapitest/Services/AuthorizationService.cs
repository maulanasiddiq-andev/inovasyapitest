using inovasyapitest.Constants;
using inovasyapitest.Dtos.Identity;
using inovasyapitest.Exceptions;
using inovasyapitest.Extensions;
using inovasyapitest.Helpers;
using inovasyapitest.Models;
using inovasyapitest.Models.Identity;
using Microsoft.EntityFrameworkCore;

namespace inovasyapitest.Services
{
    public class AuthorizationServices
    {
        private readonly ActionModelHelper actionModelHelper;
        private readonly AzPosDBContext dbContext;

        public AuthorizationServices(AzPosDBContext context)
        {
            dbContext = context;
            actionModelHelper = new ActionModelHelper();
        }

        public async Task<UserTokenLoginDto?> ValidateTokenAsync(string userId, string token)
        {
            try
            {
                if (token is null)
                {
                    throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Token"));
                }

                DateTime dateNow = DateTime.UtcNow;

                UserTokenLoginModel? userTokenLogin = await dbContext.UserTokenLogin
                    .SingleOrDefaultAsync(a => a.RecordStatus.Equals(RecordStatusConstant.Active)
                        && a.UserId.Equals(userId)
                        && a.Token.Equals(token));

                if (userTokenLogin is null)
                {
                    return null;
                }

                if (userTokenLogin.ExiredToken < dateNow)
                {
                    userTokenLogin.IsAllowAccess = false;
                }

                UserTokenLoginDto userToken = new()
                {
                    UserId = userTokenLogin.UserId,
                    IsAllowAccess = userTokenLogin.IsAllowAccess,
                    ExiredToken = userTokenLogin.ExiredToken,
                    Token = userTokenLogin.Token,
                    Browser = userTokenLogin.Browser,
                    OsVersion = userTokenLogin.OsVersion,
                    UserAgent = userTokenLogin.UserAgent,
                    TenantId = userTokenLogin.TenantId,
                    UserTokenLoginId = userTokenLogin.UserTokenLoginId
                };

                return userToken;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error validate token: {ex}");
                return null;
            }
        }
    }
}