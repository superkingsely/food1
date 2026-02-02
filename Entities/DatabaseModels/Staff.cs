using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DatabaseModels
{
    public class Staff : DbEntity
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string RoleName { get; set; }
        public string UserName { get; set; }

        [Required]
        public string PhoneNumber { get; set; }
        public string HashedPin { get; set; }
        //[Required]
        public string HashedPassword { get; set; }

        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        public string ItemPreparationAreaId { get; set; }
        public ItemPreparationArea ItemPreparationArea { get; set; }

        public string IdNumber { get; set; }
        public string UserId { get; set; }
        public BaseUser User { get; set; }
        public string Email { get; set; }
        public string RoleId { get; set; }
        public UserRole Role { get; set; }
        public bool Driver { get; set; } = false;
    }

}
