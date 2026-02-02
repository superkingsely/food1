using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
	

    public class CreateAdminDto 
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }

        public bool IsAdmin { get; set; }

        //public string IdNumber { get; set; }

        [NotMapped]
        public string HashedPassword { get; set; }

        [StringLength(maximumLength:4)]
        [NotMapped]
        public string HashedPin { get; set; }

        public string RoleName { get; set; }

        public string Email { get; set; }

        public string UserName { get; set; }

        public string RestaurantId { get; set; }
        //public Restaurant Restaurant { get; set; }

    }


    public class GetAdminDto
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string RoleName { get; set; }
        public bool IsAdmin { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateModified { get; set; }
        public bool IsActive { get; set; }
        public string IdNumber { get; set; }
        public string UserName { get; set; }
        public string RestaurantId { get; set; }
    }

    public class UpdateAdminDto
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }

        //public string UserName { get; set; }
    }
}

