using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DataTransferObjects
{
    public class AddRestaurantDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }
        public string CountryCode { get; set; }
        public bool TaxExclusive {get; set;}
        public string ContactNumber { get; set; }
        public string Email { get; set;}
        public bool KDSEnabled { get; set;}
        public bool IsQuickService { get; set;}
        public bool isFineDining { get; set;}
        public bool WhatsappEnabled { get; set;}
        public bool MultiRevCenter { get; set; }
        public bool HasWebsite { get; set;}
        public string WebsiteUrl { get; set;}
        public List<AddBannerImagesDto> BannerImages { get; set; }
        public List<AddMobileImagesDto> MobileImages { get; set; }
        public List<AddFeatureItemsDto> FeatureItems { get; set; }
        public List<AddOpeningHoursDto> OpeningHours { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int AvgPrepTime { get; set; }
        public string RestaurantType { get; set; }
        public DateTime DeliveryEnd { get; set; }
        public bool ThirdPartyDelivery { get; set; }
    }


    public class GetRestaurantDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool TaxExclusive {get; set;}
        public string ContactNumber { get; set; }
        public string Email { get; set;}
        public bool IsActive {get; set;}
        public bool KDSEnabled { get; set;}
        public bool IsQuickService { get; set;}
        public bool IsFineDining { get; set;}
        public bool MultiRevCenter { get; set;}
        public bool CanChangeRevCenter { get; set; }
        public bool IncludeAmountSold { get; set;}
        public bool AutoSwitch { get; set; }
        public string MerchantId { get; set; }
        public string BusinessId { get; set; }
        public bool ShowInActive { get; set; }
        public bool ReceiptRequired { get; set; }
        public string SettingId { get; set; }
        public bool HasWebsite { get; set;}
        public string WebsiteUrl { get; set; }
        public bool WhatsappEnabled { get; set; }
        public string RestaurantType { get; set; }
        public bool ThirdPartyDelivery { get; set; }
        public decimal PoThreshold { get; set; }
        public bool TaxInclusiveNote { get; set; }

        public List<GetBannerImagesDto> BannerImages { get; set; }
        public List<GetMobileImagesDto> MobileImages { get; set; }
        public List<GetFeatureItemsDto> FeatureItems { get; set; }
        public List<GetOpeningHoursDto> OpeningHours { get; set; }
        public List<GetStockTeamDto> StockTeams { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int AvgPrepTime { get; set; }
        public DateTime DeliveryEnd { get; set; }
    }

    public class GetWhatsappResDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string BusinessId { get; set; }
        public bool WhatsappEnabled { get; set; }
    }

    public class GetZenbedResDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        //public string Description { get; set; }
        //public bool TaxExclusive {get; set;}
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        //public bool IsActive {get; set;}
        //public bool KDSEnabled { get; set;}
        public bool IsQuickService { get; set; }
        public bool isFineDining { get; set; }
        //public bool IncludeAmountSold { get; set;}
        //public DateTime StartTime { get; set; }
        //public DateTime EndTime { get; set; }
    }

    public class GetItemPreparationAreaDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string PrinterIp { get; set; }
        public GetRevenueCenterDto RevenueCenter { get; set; }
        public bool IsActive { get; set; }
    }

    public class AddItemPreparationAreaDto
    {
        public string Name { get; set; }
        public string RevenueCenterId { get; set; }
        public string PrinterIp { get; set; }
    }

    public class UpdateItemPreparationAreaDto
    {
        public string Name { get; set; }
        public string RevenueCenterId { get; set; }
        public string PrinterIp { get; set; }
    }

    public class AddChargeTypeDto
    {
        public string RestaurantId { get; set; }
        public string Name { get; set; }
        public decimal AmountToDeduct { get; set; }
        //public string RevenueCenterId { get; set; }
        //public DateTime DeliveryDay { get; set; }
        public DayOfWeek EffectiveDay {get; set;}
        public decimal DayAmount { get; set; }
        public decimal MinAmount { get; set;}
        public DateTime ExpiryDate { get; set;}
        public List<AddChargeSourceDto> ChargeSources { get; set; }
        public List<AddTaxRevenueCenterDto> RevenueCenters { get; set; }
        public List<AddChargeServiceDto> ChargeServices { get; set; }
    }

    public class GetChargeTypeDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string Name { get; set; }
        public decimal AmountToDeduct { get; set; }
        public bool IsActive { get; set; }
    }

    public class UpdateChargeTypeDto
    {
        public string Name { get; set; }
        public decimal AmountToDeduct { get; set; }
        public decimal DayAmount { get; set; }
        public DayOfWeek EffectiveDay {get; set;}
        public string RevenueCenterId { get; set; }
        public decimal MinAmount { get; set;}
        public DateTime ExpiryDate { get; set;}
        public List<AddChargeSourceDto> ChargeSources { get; set; }
        public List<AddChargeServiceDto> ChargeServices { get; set; }
        public List<AddTaxRevenueCenterDto> RevenueCenters { get; set; }
    }

    public class AddFeatureItemsDto
    {
        public string ItemId { get; set;}
        public string Description { get; set;}
        public string ItemClassId { get; set;}
    }

    public class GetFeatureItemsDto
    {
        public string Id { get; set; }
        public string ItemId { get; set;}
        public string Item { get; set;}
        public string ImageUrl { get; set;}
        public string Description { get; set;}
        public string ItemClassId { get; set;}
        public string ItemClass { get; set;}
    }

    public class GetWhatsappFeatureItemsDto
    {
        
        public string ItemId { get; set;}
        public string Item { get; set;}
        public string ImageUrl { get; set;}
    }

    public class GetWhatsappRestaurantDto
    {
        public string Id { get; set; }

        public List<GetWhatsappFeatureItemsDto> FeatureItems { get; set; }

    }

    public class AddBannerImagesDto
    {
        public string ImageUrl { get; set; }
    }

    public class GetBannerImagesDto
    {
        public string Id { get; set; }
        public string ImageUrl { get; set;}
    }

    public class AddMobileImagesDto
    {
        public string ImageUrl { get; set;}
    }

    public class GetMobileImagesDto
    {
        public string Id { get; set; }
        public string ImageUrl { get; set;}
    }

    public class AddChargeServiceDto
    {
        public string ServiceType { get; set;}
    }

    public class GetChargeServiceDto
    {
        public string OrderCharge { get; set; }
        public string ServiceType { get; set; }
    }

    public class AddOpeningHoursDto
    {
        public string Day { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }

    public class GetOpeningHoursDto
    {
        public string Day { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }

    public class AddStockTeamDto
    {
        public string TeamName { get; set; }
        public List<string> EmailRecipients { get; set; }
    }

    public class GetStockTeamDto
    {
        public string TeamName { get; set; }
        public List<string> EmailRecipients { get; set; }
    }
}
