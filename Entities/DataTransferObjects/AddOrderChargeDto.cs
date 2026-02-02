using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.DatabaseModels;
using Entities.NonDbModels;

namespace Entities.DataTransferObjects
{
	public class AddOrderChargeDto
	{
        [Required]
        public string ChargeTypeId { get; set; }
        public List<AddChargeSourceDto> ChargeSources { get; set; }
        public List<AddChargeServiceDto> ChargeServices { get; set; }
        //public string RevenueCenterId { get; set; }
        public List<AddTaxRevenueCenterDto> RevenueCenters { get; set; }
        //public DateTime DeliveryDay { get; set; }
        public DayOfWeek EffectiveDay {get; set;}
        public decimal Amount { get; set; }
        public decimal DayAmount { get; set; }
        public string RestaurantId { get; set; }
        public decimal MinAmount { get; set;}
        public DateTime ExpiryDate { get; set;}
    }

    public class GetOrderChargeDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string ChargeTypeId { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public decimal DayAmount { get; set; }
        public string RevenueCenter { get; set; }
        public string RevenueCenterId { get; set; }
        public DayOfWeek EffectiveDay {get; set;}
        public decimal MinAmount { get; set;}
        public DateTime ExpiryDate { get; set;}
        public bool IsActive { get; set;}
        public List<GetChargeRevsDto> RevenueCenters { get; set; }
        public List<GetChargeSourceDto> ChargeSources { get; set; }
        public List<GetChargeServiceDto> ChargeServices { get; set; }

    }
    
    public class WhatsappOrderChargeDto
    {
        public string Id { get; set; }
        public string Restaurant { get; set; }
        public string ChargeTypeId { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public DateTime ExpiryDate { get; set;}
        public bool IsActive { get; set;}
        public List<GetChargeRevsDto> RevenueCenters { get; set; }
        //public List<GetChargeSourceDto> ChargeSources { get; set; }
        public List<GetChargeServiceDto> ChargeServices { get; set; }

    }

    public class GetChargeOrderDto
    {

        public string Id { get; set; }


        public string ChargeTypeId { get; set; }
        public string ChargeType { get; set; }


        public decimal Amount { get; set; }


        public string OrderChargeId { get; set; }

        public string OrderId { get; set; }
    }

    public class AddChargeSourceDto
    {
        public string SourceId { get; set; }
    }

    public class GetChargeSourceDto
    {
        public string SourceId { get; set; }
        public string Name { get; set;}
    }

    public class GetChargeRevsDto
    {
        public string RevenueCenterId { get; set; }
        public string Name { get; set;}
    }



}

