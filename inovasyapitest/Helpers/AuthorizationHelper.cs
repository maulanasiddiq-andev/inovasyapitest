using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using inovasyapitest.Models.Identity;
using inovasyapitest.Models.Masterdata;
using inovasyapitest.Settings;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace inovasyapitest.Helpers
{
    public class AuthorizationHelper
    {
        public static string GenerateRandomAlphaNumeric()
        {
            byte[] randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            string token = Convert.ToBase64String(randomNumber);

            var result = Regex.Replace(token, "[^a-zA-Z0-9]", String.Empty);

            return result;
        }

        public static string GenerateJWTToken(JwtSettings jwtSettings, DateTime tokenExpiredTime, UserModel user, TenantModel tenant, List<string> roles, List<string> roleModulNames, IEnumerable<string> features)
        {
            var secureKey = Encoding.UTF8.GetBytes(jwtSettings.Key);

            var securityKey = new SymmetricSecurityKey(secureKey);
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512);

            var jwtTokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.UserId),
                    new Claim(ClaimTypes.Sid, tenant.TenantId),
                    new Claim("nama", user.Nama),
                    // the JTI is used for our refresh token
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

                    //CRM
                    new Claim("UserId", user.UserId),
                    new Claim("TenantId", user.TenantId),
                }),

                Expires = tokenExpiredTime,
                Audience = jwtSettings.Audience,
                Issuer = jwtSettings.Issuer,
                SigningCredentials = credentials
            };


            tokenDescriptor.Subject.AddClaims(AuthorizationHelper.BuildUserRoleClaims(roles));
            tokenDescriptor.Subject.AddClaims(AuthorizationHelper.BuildUserRoleModulClaims(roleModulNames));

            tokenDescriptor.Subject.AddClaims(features.Select(f => new Claim("features", f)));

            var token = jwtTokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = jwtTokenHandler.WriteToken(token);

            return jwtToken;
        }

        public static List<Claim> BuildUserRoleClaims(List<string> roles)
        {
            List<Claim> claims = new();

            foreach (string role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role ?? ""));
            }

            return claims;
        }  

        public static List<Claim> BuildUserRoleModulClaims(List<string> roleModulNames)
        {
            List<Claim> claims = new();

            foreach (string name in roleModulNames)
            {
                claims.Add(new Claim("moduls", name ?? ""));
            }

            return claims;
        }
    }
}