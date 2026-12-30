using System.ComponentModel.DataAnnotations;

namespace inovasyapitest.Models.Identity
{
    public class RoleModel : BaseModel
	{
        [Key]
        public string RoleId { get; set; }

        [Required]
        public string TenantId { get; set; }

        [Required]
        public string Name { get; set; }
    }
}