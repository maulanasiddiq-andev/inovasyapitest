using inovasyapitest.Constants;
using inovasyapitest.Dtos.Identity;
using inovasyapitest.Exceptions;
using inovasyapitest.Extensions;
using inovasyapitest.Helpers;
using inovasyapitest.Models;
using inovasyapitest.Models.Identity;
using Microsoft.EntityFrameworkCore;

namespace inovasyapitest.Repositories.Identity
{
    public class UserRepository
    {
        private readonly AzPosDBContext dBContext;
        private readonly PasswordHasherHelper passwordHasherHelper;
        private readonly ActionModelHelper actionModelHelper;
        private readonly string userId = "";
        private readonly string tenantId = "";
        public UserRepository(AzPosDBContext dBContext)
        {
            this.dBContext = dBContext;
            passwordHasherHelper = new PasswordHasherHelper();
            actionModelHelper = new ActionModelHelper();
        }

        public async Task<UserModel?> FindByUsernameAsync(string username)
        {
            UserModel? user = await dBContext.User
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Username.ToLower().Equals(username.ToLower()) && a.RecordStatus.Equals(RecordStatusConstant.Active));
            return user;
        }

        public async Task<UserModel?> FindByIdAsync(string id, string tenantId)
        {
            UserModel? user = await dBContext.User.AsNoTracking()
                .SingleOrDefaultAsync(a => a.UserId.Equals(id) && a.TenantId.Equals(tenantId));

            return user;
        }

        public async Task<UserModel?> FindByIdAsync(string id)
        {
            UserModel? user = await dBContext.User.AsNoTracking()
                .SingleOrDefaultAsync(a => a.UserId.Equals(id) && a.TenantId.Equals(tenantId));

            return user;
        }

        public async Task<bool> LoginValidationAsync(UserLoginDto userLogin)
        {
            if (userLogin is null)
            {
                throw new KnownException(ErrorMessageConstant.InvalidLogin);
            }

            UserModel? user = await FindByUsernameAsync(userLogin.Username);

            if (user is null)
            {
                throw new KnownException(ErrorMessageConstant.InvalidLogin);
            }

            // Password Validation
            bool isValidPassword = passwordHasherHelper.IsValidPassword(user.HashPassword, userLogin.Password);

            if (!isValidPassword)
            {
                // Update Failed Count
                await AddAccessFailedCount(userLogin.Username);
            }

            return isValidPassword;
        }

        public async Task AddAccessFailedCount(string username)
        {
            UserModel? existUser = await FindByUsernameAsync(username);

            if (existUser is null)
            {
                throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("User"));
            }

            existUser.AccessFailedCount += 1;

            if (existUser.AccessFailedCount == AuthConstant.MaximumAccessFailed)
            {
                existUser.IsLocked = true;
            }

            actionModelHelper.AssignUpdateModel(existUser, userId);

            dBContext.Update(existUser);
            await dBContext.SaveChangesAsync();
        }

        public Task UpdateLastAccessWithTaskByUserIdAsync(string userId, string tenantId)
        {
            Task updateTask = Task.Run(async () =>
            {
                try
                {
                    await UpdateLastAccessByUserId(userId, tenantId);
                }
                catch { }
            });

            updateTask.Wait();

            return Task.CompletedTask;
        }

        public async Task UpdateLastAccessByUserId(string userId, string tenantId)
        {
            UserModel? existUser = await FindByIdAsync(userId, tenantId);

            if (existUser is null)
            {
                throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("User"));
            }

            existUser.LastAccessDate = DateTime.UtcNow;

            actionModelHelper.AssignUpdateModel(existUser, userId);

            dBContext.Update(existUser);
            await dBContext.SaveChangesAsync();
            dBContext.Entry(existUser).State = EntityState.Detached;
        }
    }
}