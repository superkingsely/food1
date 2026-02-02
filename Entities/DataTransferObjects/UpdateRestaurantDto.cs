namespace Entities.DataTransferObjects
{
    public class UpdateRestaurantDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool KDSEnabled { get; set; }
        public bool TaxExclusive { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public bool IsQuickService { get; set; } 
        public bool MultiRevCenter { get; set;}
        public bool isFineDining { get; set; }
        public bool WhatsappEnabled { get; set;} 
        public bool HasWebsite { get; set;}
        public string WebsiteUrl { get; set;} 
        //public decimal LoyaltyValue { get; set;}
        public List<AddBannerImagesDto> BannerImages { get; set; }
        public List<AddMobileImagesDto> MobileImages { get; set; }
        public List<AddFeatureItemsDto> FeatureItems { get; set; }
        public List<AddOpeningHoursDto> OpeningHours { get; set; }
        public List<AddStockTeamDto> StockTeams { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int AvgPrepTime { get; set; }
        public string RestaurantType { get; set; }
        public DateTime DeliveryEnd { get; set; }
        public bool ThirdPartyDelivery { get; set; }
    }

    public class UpdateRestaurantImageDto
    {
       
        public List<AddBannerImagesDto> BannerImages { get; set; }
        public List<AddMobileImagesDto> MobileImages { get; set; }
       
    }
}
