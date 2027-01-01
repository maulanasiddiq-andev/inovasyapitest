using inovasyapitest.Constants;
using inovasyapitest.Dtos.Identity;
using inovasyapitest.Dtos.Response;
using inovasyapitest.Exceptions;
using inovasyapitest.Helpers;
using inovasyapitest.Models.Identity;
using inovasyapitest.Models.Masterdata;
using inovasyapitest.Repositories.Identity;
using inovasyapitest.Repositories.Masterdata;
using inovasyapitest.Services;
using inovasyapitest.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace inovasyapitest.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TokenController : ControllerBase
    {
        private readonly UserRepository userRepository;
        private readonly TenantRepository tenantRepository;
        private readonly UserRoleRepository userRoleRepository;
        private readonly RoleRepository roleRepository;
        private readonly UserTokenLoginRepository userTokenLoginRepository;
        private readonly SubscriptionFeatureService subscriptionFeatureService;
        private readonly JwtSettings jwtSettings;
        private string userId, tenantId = "";
        public TokenController(
            UserRepository userRepository,
            TenantRepository tenantRepository,
            UserRoleRepository userRoleRepository,
            RoleRepository roleRepository,
            SubscriptionFeatureService subscriptionFeatureService,
            IOptions<JwtSettings> jwtSettings,
            UserTokenLoginRepository userTokenLoginRepository
        )
        {
            this.userRepository = userRepository;
            this.tenantRepository = tenantRepository;
            this.userRoleRepository = userRoleRepository;
            this.roleRepository = roleRepository;
            this.userTokenLoginRepository = userTokenLoginRepository;
            this.jwtSettings = jwtSettings.Value;
            this.subscriptionFeatureService = subscriptionFeatureService;
        }

        [HttpPost]
        public async Task<BaseResponse> LoginAsync([FromBody] UserLoginDto userLogin)
        {
            try
            {
                if (userLogin is null)
                    throw new KnownException(ErrorMessageConstant.MethodParameterNull);

                var validator = new UserLoginValidator();
                var results = validator.Validate(userLogin);

                if (!results.IsValid)
                {
                    var errorMessages = results.Errors.Select(a => a.ErrorMessage).ToList();
                    return new BaseResponse(false, data: userLogin, messages: errorMessages);
                }

                var user = await userRepository.FindByUsernameAsync(userLogin.Username);
                if (user is null)
                    throw new KnownException(ErrorMessageConstant.InvalidLogin);

                userId = user.UserId;
                tenantId = user.TenantId;

                if (user.IsLocked == true)
                    throw new KnownException(ErrorMessageConstant.LockedAccount);

                // Password Validation
                var validLogin = await userRepository.LoginValidationAsync(userLogin);
                if (validLogin == false)
                    throw new KnownException(ErrorMessageConstant.InvalidLogin);

                var tenant = await tenantRepository.FindActiveByIdAsync(user.TenantId) ?? throw new KnownException(ErrorMessageConstant.TenantTidakDitemukan);

                var requestOriginUrl = string.IsNullOrEmpty(Request.Headers["Origin"]) ? Request.Headers["Host"].ToString() : Request.Headers["Origin"].ToString();
                string loginUrl = "";

                if (!string.IsNullOrEmpty(requestOriginUrl))
                {
                    string tokenLoginUrl = AuthorizationHelper.GenerateRandomAlphaNumeric();
                    loginUrl = $"{requestOriginUrl}/login?token={tokenLoginUrl}";
                }

                TokenDto tokenDto = await GenerateAndSaveLoginToken(user, loginUrl, tenant);

                //Update last access
                await userRepository.UpdateLastAccessWithTaskByUserIdAsync(userId, tenantId);

                string message = "";

                // if (tenant != null && user.IsUseTelegramForLogin)
                // {
                //     string namaUser = $"{user.Nama}, {tenant.Nama}";

                //     telegramNotificationService.SendLoginLink(tenant.TelegramBotId, user.TelegramChatId, namaUser, loginUrl);

                //     tokenDto.NeedTelegramToLogin = true;
                //     tokenDto.IsValidLogin = false;
                //     tokenDto.Token = null;
                //     tokenDto.RefreshToken = null;
                //     message = "Token sudah terkirim ke telegram";
                // }

                // activityLogService.SaveUserActivityLog(this.GetActionName(), userId, tenantId, tokenDto.ConvertToJson());

                return new BaseResponse(true, tokenDto, message);
            }
            catch (KnownException ex)
            {
                if (ex.IsSaveToLog)
                {
                    // activityLogService.SaveErrorLog(ex, this.GetActionName(), userId, tenantId, userLogin.ConvertToJson());
                }

                return new BaseResponse(false, ex.Message);
            }
            catch (Exception ex)
            {
                // activityLogService.SaveErrorLog(ex, this.GetActionName(), userId, tenantId, userLogin.ConvertToJson());
                return new BaseResponse(false, ErrorMessageConstant.UnknowException);
            }
        }

        private async Task<TokenDto> GenerateAndSaveLoginToken(UserModel user, string loginUrl, TenantModel tenant)
        {
            var roles = await userRoleRepository.FindRoleNamesByUserIdAsync(user.UserId);
            var roleIds = await userRoleRepository.FindRoleIdsByUserIdAsync(user.UserId);

            var roleModulNames = await roleRepository.GetRoleModulNameByRoleIds(roleIds, user.TenantId);

            DateTime expiredToken = DateTime.UtcNow.AddHours(jwtSettings.TokenExpirationInHour);

            var userAgent = string.IsNullOrEmpty(Request.Headers["User-Agent"]) ? "" : Request.Headers["User-Agent"].ToString();

            var features = await subscriptionFeatureService.GetFeaturesAsync(user.TenantId, forceRefresh: true);
            var jwtToken = AuthorizationHelper.GenerateJWTToken(jwtSettings, expiredToken, user, tenant, roles, roleModulNames, features);

            //Save UserTokenLogin
            var userTokenLogin = new UserTokenLoginModel
            {
                UserId = user.UserId,
                TenantId = user.TenantId,
                IsAllowAccess = true,
                ExiredToken = expiredToken,
                Token = jwtToken,
                UrlLoginToken = loginUrl,
                Browser = "Unknow",
                Device = "Unknow",
                OsVersion = "Unknow",
                Location = "Unknow",
                UserAgent = userAgent,
                RecordStatus = RecordStatusConstant.Active,
                CreatedBy = user.UserId,
                ModifiedBy = user.UserId,
                RefreshToken = AuthorizationHelper.GenerateRandomAlphaNumeric(),
                ExpiredRefreshToken = DateTime.UtcNow.AddHours(jwtSettings.RefreshTokenExpirationInHour),
                CreatedTime = DateTime.UtcNow,
                ModifiedTime = DateTime.UtcNow,
                Deskripsi = "",
            };

            await userTokenLoginRepository.CreateAsync(userTokenLogin);

            TokenDto tokenDto = new()
            {
                NeedTelegramToLogin = false,
                IsValidLogin = true,
                Token = jwtToken,
                RefreshToken = userTokenLogin.RefreshToken,
                RefreshTokenExpiryTime = userTokenLogin.ExpiredRefreshToken.Value
            };

            return tokenDto;
        }
    }
}