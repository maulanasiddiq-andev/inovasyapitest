using inovasyapitest.Constants;
using inovasyapitest.Exceptions;
using inovasyapitest.Extensions;
using inovasyapitest.Helpers;
using inovasyapitest.Models;
using inovasyapitest.Models.Identity;

namespace inovasyapitest.Repositories.Identity
{
    public class UserTokenLoginRepository
    {
        private readonly AzPosDBContext dbContext;
        private readonly ActionModelHelper actionModelHelper;
        private readonly string userId = "";
        private readonly string tenantId = "";
        private readonly string tableName = "UserTokenLogin";
        public UserTokenLoginRepository(
            AzPosDBContext dbContext
        )
        {
            this.dbContext = dbContext;
            actionModelHelper = new ActionModelHelper();
        }

        public async Task CreateAsync(UserTokenLoginModel userTokenLogin)
        {
            if (userTokenLogin is null)
            {
                throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("User Token"));
            }

            actionModelHelper.AssignCreateModel(userTokenLogin, tableName, userTokenLogin.UserId, userTokenLogin.TenantId);

            dbContext.Add(userTokenLogin);
            await dbContext.SaveChangesAsync();
        }       
    }
}