using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace inovasyapitest.Models.Identity
{
    public class UserRoleModel : BaseModel
    {
        [Key]
        public string UserRoleId { get; set; }

        [Required]
        public string TenantId { get; set; }

        [Required]
        public string RoleId { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Rolename { get; set; }

        [ForeignKey("UserId")]
        public virtual UserModel User { get; set; }

        [ForeignKey("RoleId")]
        public virtual RoleModel Role { get; set; }
    }
}