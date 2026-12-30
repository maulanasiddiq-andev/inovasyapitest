namespace inovasyapitest.Dtos.Response
{
    public class TokenDto
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public bool NeedTelegramToLogin { get; set; }
        public bool IsValidLogin { get; set; }
    }
}