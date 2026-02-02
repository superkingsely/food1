using System;
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
        public class AddVendorDto
        {
        [Required]
        public string Name { get; set; }

        public string RestaurantId { get; set; }
     
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Website { get; set; }
        //public string Currency { get; set; }
        //public string PaymentTerms { get; set; }
        //public string StreetName { get; set; }
        //public string StreetNumber { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Purpose { get; set;}
        public string AccountNumber { get; set;}
        public string Bank { get; set;}
        public string SecondaryContact { get; set; }
        public string SocialMediaHandle { get; set; }
        public string NafdacRegistrationNumber { get; set; }
        public string NafdacRegistrationProof { get; set; }
        public string CACRegistrationNumber { get; set; }
        public string CACRegistrationProof { get; set; }
        public string MenuList { get; set; }
        public string TaxIdentificationNumber { get; set; }
        public string ProductCategory { get; set; }
        public List<string> DeliveryLocations { get; set; }
        public List<AddVendorItemsDto> VendorItems { get; set; }
    }

        public class GetVendorDto
        {
        public string Id { get; set; }
        public string Name { get; set; }

        public string RestaurantId { get; set; }

        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Website { get; set; }
        public string Currency { get; set; }
        //public string PaymentTerms { get; set; }
        //public string StreetName { get; set; }
        //public string StreetNumber { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Purpose { get; set;}
        public string AccountNumber { get; set;}
        public string Bank { get; set;}
        public string SecondaryContact { get; set; }
        public string SocialMediaHandle { get; set; }
        public string NafdacRegistrationNumber { get; set; }
        public string NafdacRegistrationProof { get; set; }
        public string CACRegistrationNumber { get; set; }
        public string CACRegistrationProof { get; set; }
        public string MenuList { get; set; }
        public string TaxIdentificationNumber { get; set; }
        public string ProductCategory { get; set; }
        public bool IsActive { get; set; }
        public List<string> DeliveryLocations { get; set; }
        public List<GetVendorItemsDto> VendorItems { get; set; }
    }

        public class UpdateVendorDto
        {
            
        public string Name { get; set; }

        public string RestaurantId { get; set; }

        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Website { get; set; }
        //public string Currency { get; set; }
        //public string PaymentTerms { get; set; }
        //public string StreetName { get; set; }
        //public string StreetNumber { get; set; }
        public string Purpose { get; set;}
        public string AccountNumber { get; set;}
        public string Bank { get; set;}
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string SecondaryContact { get; set; }
        public string SocialMediaHandle { get; set; }
        public string NafdacRegistrationNumber { get; set; }
        public string NafdacRegistrationProof { get; set; }
        public string CACRegistrationNumber { get; set; }
        public string CACRegistrationProof { get; set; }
        public string MenuList { get; set; }
        public string TaxIdentificationNumber { get; set; }
        public string ProductCategory { get; set; }

        public List<AddVendorItemsDto> VendorItems { get; set; }
    }

    public class AddVendorItemsDto
    {
        public string ItemId { get; set; }
    }

    public class GetVendorItemsDto
    {
        public string ItemId { get; set; }
        public string Name { get; set; }
        public string Vendor { get; set; }
    }
    
}

