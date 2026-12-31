namespace inovasyapitest.Dtos.Identity
{
    public class UserTokenLoginDto
    {
        public string? UserTokenLoginId { get; set; }

        public string? TenantId { get; set; }

        public string? UserId { get; set; }

        public string? Token { get; set; }

        public DateTime? ExiredToken { get; set; }

        public string? RefreshToken { get; set; }

        public DateTime? ExpiredRefreshToken { get; set; }

        public bool? IsAllowAccess { get; set; }

        public string? UrlLoginToken { get; set; }

        /// <summary>
        /// Browser and version
        /// </summary>
        public string? Browser { get; set; }

        public string? Device { get; set; }

        /// <summary>
        /// OS dan Version
        /// </summary>
        public string? OsVersion { get; set; }

        public string? UserAgent { get; set; }

        public string? Location { get; set; }

        public double? LocationLatitude { get; set; }

        public double? LocationLongitude { get; set; }
    }
}