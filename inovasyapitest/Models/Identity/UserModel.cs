using System.ComponentModel.DataAnnotations;

namespace inovasyapitest.Models.Identity
{
    public class UserModel : BaseModel
    {
        [Key]
        public string UserId { get; set; }

        [Required]
        public string TenantId { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Nama { get; set; }

        [Required]
        public string HashPassword { get; set; }

        public string? Email { get; set; }

        public DateTime? LastAccessDate { get; set; }

        public bool? IsLocked { get; set; }

        public int? AccessFailedCount { get; set; }

        public string? Phone { get; set; }

        public bool? PhoneConfirmed { get; set; }

        public bool? EmailConfirmed { get; set; }

        /// <summary>
        /// Chat ID with bot related to Karyawan
        /// </summary>
        public string? TelegramChatId { get; set; }

        public bool IsUseTelegramForLogin { get; set; }

        public virtual ICollection<UserRoleModel> UserRoles { get; set; }
    }
}