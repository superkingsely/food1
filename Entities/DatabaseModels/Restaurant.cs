using Entities.NonDbModels;

namespace Entities.DatabaseModels
{
    public class Restaurant : BaseEntity
    {
        public string Code { get; set; } = "100";
        public bool KDSEnabled { get; set;}
        public bool TaxExclusive {get; set;}
        public string ContactNumber { get; set; }
        public string Email { get; set;}
        public string BusinessId { get; set;}
        public string WhatsappOutletId { get; set;}
        public bool IsQuickService { get; set; } = false;
        public bool isFineDining { get; set;} = false;
        public bool WhatsappEnabled { get; set;} = false;
        public bool MultiRevCenter { get; set; }
        public bool HasWebsite { get; set; }
        public RestaurantSetting RestaurantSetting { get; set; }
        public string CountryCode { get; set; }
        public string WebsiteUrl { get; set;}
        public decimal TransactionFee { get; set;}
        public string RestaurantType { get; set; }
        // public decimal LoyaltyValue { get;}
        public List<BannerImages> BannerImages { get; set; }
        public List<MobileImages> MobileImages { get; set; }
        public List<FeatureItems> FeatureItems { get; set; }
        public List<StockTeams> StockTeams { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int AvgPrepTime { get; set; }
        public DateTime DeliveryEnd { get; set; }
        public List<OpeningHours> OpeningHours { get; set; }
        public bool ThirdPartyDelivery { get; set; }
        public decimal ChowDeckVirtualAccount { get; set; }
        public PayoutType PayoutType { get; set; }  
        public bool PayoutEnabled { get; set; }
        
    }

    public class OpeningHours : DbEntity
    {
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string Day { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
