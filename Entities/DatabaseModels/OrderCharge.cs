using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class OrderCharge : DbEntity
    {
        //[Required]
        public string ChargeTypeId { get; set; }
        public ChargeType ChargeType { get; set; }
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        //public string RevenueCenterId { get; set; }
        public List<ChargeRevenueCenter> RevenueCenters { get; set; }
        //public RevenueCenter RevenueCenter { get; set; }
        //public DateTime DeliveryDay { get; set; }
        public DayOfWeek EffectiveDay {get; set;}
        public List<ChargeSource> ChargeSources { get; set; }
        public List<ChargeService> ChargeServices { get; set;}
        public decimal Amount { get; set; }
        public decimal DayAmount { get; set; }
        public decimal MinAmount { get; set;}
        public DateTime ExpiryDate { get; set;}
    }

    public class ChargeOrder : DbEntity
    {
        //[Required]
        public string ChargeTypeId { get; set; }
        public ChargeType ChargeType { get; set; }
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public string Name { get; set; }

        public decimal Amount { get; set; }

        [Required]
        public string OrderChargeId { get; set; }
        public OrderCharge OrderCharge { get; set; }

        [Required]
        public string OrderId { get; set; }
        public Order Order { get; set; }


    }
    public class ChargeService : DbEntity
    {
        public OrderCharge OrderCharge {get; set; }
        public string OrderChargeId {get; set; }
        public string ServiceType { get; set;}
        

    }

}
