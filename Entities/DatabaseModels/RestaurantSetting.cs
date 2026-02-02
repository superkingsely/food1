using System.ComponentModel.DataAnnotations;
using Entities.Consts;
using Entities.NonDbModels;

namespace Entities.DatabaseModels
{
    public class RestaurantSetting : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string TimeZone { get; set; } = SystemTimeZones.Lagos;
        public bool IncludeMerchantCopy { get; set; } = true;
        public bool StockControl { get; set; } = false;
        public bool StockOversell { get; set; } = false;
        public string CurrencyCode { get; set; } = Currency.NGN.ToString();
        //public bool SeatAllocation { get; set; } = false;
        public bool IncludePOSImages { get; set; } = false;
        public bool IncludeAmountSold { get; set;}
        public bool RevSelect { get; set; } = true; 
        public bool CanChangeRevCenter { get; set; } = true; 
        public bool AutoSwitch { get; set; } 
        public bool ShowInActive { get; set; } = true;
        public bool ReceiptRequired { get; set; } = false;
        public string MerchantId { get; set; }
        public decimal PoThreshold { get; set; }
        public bool TaxInclusiveNote { get; set; } = true;
    }
}
