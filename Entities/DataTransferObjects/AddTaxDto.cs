using System;
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddTaxDto
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string RestaurantId {get; set;}
        public List<AddTaxRevenueCenterDto> RevenueCenters { get; set; }

    }

    public class GetTaxDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string RestaurantId {get; set;}
        public List<GetTaxRevenueCenterDto> RevenueCenters { get; set; }
        public DateTime DateCreated {get; set;}
        public bool IsActive { get; set; }
    }

    public class UpdateTaxDto
    {
        public string Name { get; set; }
        [Required]
        public decimal Amount { get; set; }
        public List<AddTaxRevenueCenterDto> RevenueCenters { get; set; }
    }
    
}

