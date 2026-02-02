using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddLoyaltyConfigDto
    {   
        public string RestaurantId { get; set; }
        public string Name { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        //cost 
        //public decimal LoyaltyValue { get; set; }
        public List<AddLoyaltyRevDto> LoyaltyRev { get; set; }

    }

    public class AddLoyaltyRevDto
    {
        public string RevenueCenterId { get; set; }
        public decimal PointsToAllocate { get; set; }
        public decimal MinSpend { get; set; }
        public decimal LoyaltyValue { get; set; }

    }

    public class GetLoyaltyConfigDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set;}
        public string Name { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        //public decimal LoyaltyValue { get; set; }
        public List<GetLoyaltyRevDto> LoyaltyRev { get; set; } 
        public bool IsActive { get; set; } 
        public DateTime DateCreated { get; set; }
    }

    public class GetLoyaltyRevDto
    {
        public string Id { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public decimal LoyaltyValue { get; set; }
        public decimal PointsToAllocate { get; set; }
        public decimal MinSpend { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public class UpdateLoyaltyConfigDto
    {
        //public decimal LoyaltyValue { get; set; }
        public string Name { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public List<AddLoyaltyRevDto> LoyaltyRev { get; set; }

       
       
    }

}
