using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class Vendor : DbEntity
    {
        [Required]
        public string Name { get; set; }
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public string Email { get; set; }
        public string PhoneNumber { get; set; }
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
        public string Website { get; set; }
        public string Currency { get; set; } 
        public string Purpose { get; set;}
        public string AccountNumber { get; set;}
        public string Bank { get; set;}
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }

        public List<VendorItems> VendorItems { get; set; }
    }

    public class VendorItems : DbEntity
    {
        public string VendorId { get; set; }
        public Vendor Vendor { get; set; }
        public string ItemId { get; set; }
        public Item Item { get; set; }
    }

}


