using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
	public class AddStaffDto
	{
        
        public string FirstName { get; set; }

        public string LastName { get; set; }
        public string UserName { get; set; }
        public string RoleName { get; set; }

        public string PhoneNumber { get; set; }

        public string HashedPassword { get; set; }
        public string ConfirmPassword { get; set; }

        [StringLength(maximumLength:4)]
        public string HashedPin { get; set; }
        public string RestaurantId { get; set; }
        public string RevenueCenterId { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public string RoleId { get; set; }
        public bool Driver { get; set; }

        //public string UserName { get; set; }

        public string Email { get; set; }
    }

    public class GetStaffDto
    {
        public string Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }

        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string RestaurantType { get; set; }

        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public string Logo { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public string ItemPreparationArea { get; set; }

        public string IdNumber { get; set; }
        public string OldPin { get; set; }

        public string Email { get; set; }
        public string UserName { get; set;}

        public string RoleName { get; set; }
        public string RoleId { get; set; }
        public bool Driver { get; set; }
        public bool IsActive { get; set; }
    }

    public class UpdateStaffDto
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }
        public string RoleName { get; set; }
        public string Email { get; set; }
        public string IdNumber { get; set; }
        public string UserName { get; set; }
        public string RoleId { get; set; }
        public bool Driver { get; set; }

        //public string RestaurantId { get; set; }

        public string RevenueCenterId { get; set; }
    }
}

