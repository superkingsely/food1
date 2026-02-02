using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
	

    public class AddCustomerDto 
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        //public bool IsCustomer { get; set; }
        [NotMapped]
        public string HashedPassword { get; set; }
        public string ConfirmPassword { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string RestaurantId { get; set; }
        public string SourceId { get; set; }

    }

    public class AddCustomerOrderDto 
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string RestaurantId { get; set; }
        public string SourceId { get; set; }

    }


    public class GetCustomerDto
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateModified { get; set; }
        public bool IsActive { get; set; }
        public string UserName { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string SourceId { get; set; }
        public string Source { get; set; }

        public GetCustomerLoyaltyDto Loyalty { get; set; }
    }

    public class GetCustomerLoyaltyDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string CustomerId { get; set; }
        public string Customer { get; set; }
        public decimal Points { get; set; }
    }

    public class UpdateCustomerDto
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public string UserName { get; set; }
    }
}

