using System.ComponentModel.DataAnnotations;

namespace inovasyapitest.Models.Identity
{
    public class RoleModulModel : BaseModel
    {
        [Key]
        public string RoleModulId { get; set; }

        [Required]
        public string TenantId { get; set; }

        [Required]
        public string RoleId { get; set; }

        [Required]
        public string RoleName { get; set; }

        [Required]
        public string Group { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Modul { get; set; }

        [Required]
        public string GroupModul { get; set; }
    }
}