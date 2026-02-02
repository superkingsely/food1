using System;

namespace Entities.DataTransferObjects
{
    public class AddRestaurantSettingDto
    {
        public string RestaurantId { get; set; }
        public string TimeZone { get; set; }
        public bool IncludeMerchantCopy { get; set; }
        public bool StockControl { get; set; } = false;
        public string CurrencyCode { get; set; } = "NGN";
        public bool IncludeAmountSold { get; set;}
        public bool RevSelect { get; set; } = true; 
        public bool AutoSwitch { get; set; } 
        public string MerchantId { get; set; }
        public bool ReceiptRequired { get; set; }
        public bool ShowInActive { get; set; }
        public decimal PoThreshold { get; set; }
        //public bool SeatAllocation { get; set; }
    }

    public class GetRestaurantSettingDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string TimeZone { get; set; }
        public bool IncludeMerchantCopy { get; set; }
        public bool StockControl { get; set; }
        public string CurrencyCode { get; set; }
        //public bool SeatAllocation { get; set; }
        public bool IncludePOSImages { get; set; }
        public bool StockOversell { get; set; }
        public bool IncludeAmountSold { get; set;}
        public bool RevSelect { get; set; } 
        public bool CanChangeRevCenter { get; set; }
        public bool AutoSwitch { get; set; } 
        public bool ShowInActive { get; set; }
        public bool ReceiptRequired { get; set; }
        public string MerchantId { get; set; }
        public decimal PoThreshold { get; set; }
        public bool TaxInclusiveNote { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public class UpdateRestaurantSettingDto
    {
        public bool IncludeMerchantCopy { get; set; }
        public bool StockControl { get; set; }
        //public bool SeatAllocation { get; set; }
        public bool StockOversell { get; set; }
        public bool IncludeAmountSold { get; set; }
        public bool RevSelect { get; set; }
        public bool CanChangeRevCenter { get; set; }
        public bool AutoSwitch { get; set; }
        public string MerchantId { get; set; }
        public bool ShowInActive { get; set; }
        public bool ReceiptRequired { get; set; }
        public decimal PoThreshold { get; set; }
        public bool TaxInclusiveNote { get; set; }
    }
}
