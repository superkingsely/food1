using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DatabaseModels
{
    public class RoleClaim : DbEntity
    {
        [Required]
        public string RoleId { get; set; }
        public UserRole Role { get; set; }

        // public string RoleId { get; set; }
        // public CustomRole Role { get; set;}

        [Required]
        public string ClaimId { get; set; }
        public CustomClaim Claim { get; set; }

        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
    }
}