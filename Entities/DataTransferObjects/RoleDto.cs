using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
    public class CreateRoleDto
    {
        [Required]
        public string RoleName { get; set; }
    }
}
