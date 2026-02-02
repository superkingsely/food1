using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
	public class AddRevenueCenterDto
	{
		public string Name { get; set; }
		public string RestaurantId { get; set; }
        public string Logo { get; set; }
        public string PhoneNumber { get; set; }
        public string ReceiptPrinter { get; set; }
        public string State { get; set; }
        public string Address { get; set; }
        public string PickUpAddress { get; set; }
        public bool PickupAvailable {get; set;}
        public bool StockControl { get; set; } 
        public bool Packaging {get; set;}
	
	}

    public class AddItemRevenueCenterDto
    {
        //public string ItemId { get; set; }
        public string RevenueCenterId { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal CostPrice { get; set; }

    }

    public class AddClassRevenueCenterDto
    {
        //public string ItemId { get; set; }
        public string RevenueCenterId { get; set; }
        //public decimal SellingPrice { get; set; }

    }

    public class AddTaxRevenueCenterDto
    {
        //public string ItemId { get; set; }
        public string RevenueCenterId { get; set; }
        //public decimal SellingPrice { get; set; }

    }

    public class AddDeviceTokenDto
    {
        public string Token { get; set; }
       

    }

    public class GetItemRevenueCenterDto
    {
        public string ItemId { get; set; }
        public string Item { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal CostPrice { get; set; }

    }
    public class GetStockItemRevenueCenterDto
    {
        public string Item { get; set; }
        public string RevenueCenter { get; set; }
        //public decimal SellingPrice { get; set; }
        public decimal CostPrice { get; set; }

    }

    public class GetItemRevenueCenterLite
    {
        public string ItemId { get; set; }
        public string Item { get; set; }
        public decimal SellingPrice { get; set; }
        //public decimal CostPrice { get; set; }

    }

    public class GetPackageRevenueCenterDto
    {
        public string ItemPackageId { get; set; }
        public string ItemPackage { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public decimal SellingPrice { get; set; }

    }

    public class GetParentRevenueCenterDto
    {
        public string ItemParentId { get; set; }
        public string ItemParent { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public decimal SellingPrice { get; set; }

    }

    public class GetRecipeRevenueCenterDto
    {
        public string ItemRecipeId { get; set; }
        public string ItemRecipe { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public decimal SellingPrice { get; set; }

    }

    public class GetClassRevenueCenterDto
    {
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }

    }

    public class GetTaxRevenueCenterDto
    {
        public string TaxId { get; set; }
        public string Tax { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }

    }

    public class UpdateRevenueCenterDto
	{
		public string Name { get; set; }
        public string Logo { get; set; }
        public string PhoneNumber { get; set; }
        public string ReceiptPrinter { get; set; }
        public string State { get; set; }
        public string Address { get; set; }
        public string PickUpAddress { get; set; }
        public bool PickupAvailable {get; set;}
        public bool StockControl { get; set; }
        public bool Packaging {get; set;} 
        //public List<AddDeviceTokenDto> DeviceTokens { get; set; }
	}

    public class GetRevenueCenterDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        //public List<GetRevCenterAreaDto> PreparationAreas { get; set; }
        //public string RestaurantId { get; set; }
		public GetRestaurantDto Restaurant {get; set;}
        public string Logo { get; set; }
        public string ReceiptPrinter { get; set; }
        public string PhoneNumber { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set;}
        public string State { get; set; }
        public string Address { get; set; }
        public string PickUpAddress { get; set; }
        public bool PickupAvailable {get; set;}
        public bool StockControl { get; set; } 
        public bool Packaging {get; set;}
		public bool IsActive {get; set;}
    }

    public class GetOfficeRevenueCenterDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Name { get; set; }
        //public List<GetRevCenterAreaDto> PreparationAreas { get; set; }
        //public string RestaurantId { get; set; }
		// public GetRestaurantDto Restaurant {get; set;}
        public string Logo { get; set; }
        public string ReceiptPrinter { get; set; }
        public string PhoneNumber { get; set; }
        public string State { get; set; }
        public string Address { get; set; }
        public string PickUpAddress { get; set; }
        public bool PickupAvailable {get; set;}
		public bool IsActive {get; set;}
    }

    public class GetZenbedCenterDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        //public List<GetRevCenterAreaDto> PreparationAreas { get; set; }
        //public string RestaurantId { get; set; }
		public GetZenbedResDto Restaurant {get; set;}
        public string Logo { get; set; }
		public bool IsActive {get; set;}
    }

}

