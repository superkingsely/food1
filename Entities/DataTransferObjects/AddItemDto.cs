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
    public class AddItemDto
    {
        public string Name { get; set; }

        public string ImageUrl { get; set; }

        //public string ImageAltText { get; set; }

        public string RevenueCenterId { get; set; }
        //public string SalesTaxId {get; set;}

        public string UnitOfMeasurementId { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public string StoreLocationId { get; set; }
        public int Unit { get; set; } 

        public List<AddItemVendorDto> Vendors { get; set; }
        public List<AddItemSourceDto> Sources { get; set; }
        //public List<AddRecipeItemDto> RecipeItems { get; set; }
        
        public string RestaurantId { get; set; }
        public string TaxId {get; set;}

        public string ItemClassId { get; set; }

        public string ItemType { get; set; }

        public string ItemGroup { get; set; }

        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }
        

        //public ItemStatus ItemStatus { get; set; }
    }

    public class UpdateItemDto
    {
        public string Name { get; set; }

        // public string ImageUrl { get; set; }

        // public string ImageAltText { get; set; }

        public string RevenueCenterId { get; set; }

        public string ItemClassId { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public string StoreLocationId { get; set; }

        //public string ItemType { get; set; }

        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }
        public List<AddItemSourceDto> Sources { get; set; }

    }

    public class GetItemDto
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string ImageUrl { get; set; }
        public GetRevenueCenterDto RevenueCenter { get; set; }

        public GetItemClassDto ItemClass { get; set; }

        //public string ItemType { get; set; }

        public string ItemGroup { get; set; }
        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public string StoreLocationId { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public int Unit { get; set; } 
        public List<GetItemVendorDto> Vendors { get; set; }
        public List<GetItemSourceDto> Sources { get; set; }
        public string TaxId {get; set;}
        public bool IsActive {get; set;}
    }

    public class GetSimpleItemDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        // public string ItemPreparationAreaId { get; set; }
        // public string ItemGroup { get; set; }
        // //public string ImageUrl { get; set; }
        // public int Unit { get; set; } 
       
    }

    public class GetSimplifiedItemDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string RevenueCenter { get; set; }
        public decimal CostPrice { get; set; }
        //public string RevenueCenterId { get; set; }
        public string ItemClassId { get; set; }
        //public string StoreLocationId { get; set; }
        public string ItemClass { get; set; }
        public string ItemGroup { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public decimal SellingPrice { get; set; }
        public string ImageUrl { get; set; }
        public string TaxId {get; set;}
        //public bool IsActive {get; set;}
        public int Unit { get; set; } 
       
    }

    public class GetOfficeItemDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string RevenueCenter { get; set; }
        public string StoreLocation { get; set; }
        //public string RevenueCenterId { get; set; }
        //public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string ItemGroup { get; set; }
        //public string ItemPreparationAreaId { get; set; }
        public decimal SellingPrice { get; set; }
        //public string ImageUrl { get; set; }
        //public string TaxId {get; set;}
        public bool IsActive {get; set;}
        //public int Unit { get; set; } 
       
    }
    public class GetMultipleItemDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string RevenueCenter { get; set; } 
        public string RevenueCenterId { get; set; }
        public string StoreLocation { get; set; }
        public string StoreLocationId { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string ItemGroup { get; set; }
        //public string ItemPreparationAreaId { get; set; }
        public decimal SellingPrice { get; set; }
        //public string ImageUrl { get; set; }
        //public string TaxId {get; set;}
        public bool IsActive {get; set;}
        //public int Unit { get; set; } 
       
    }
    public class ListItemOrder
    {
        public List<GetItemOrderDto> Items { get; set;}
    }

    public class GetItemOrderDto
    {
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string UnitOfMeasure { get; set; }
        public string OrderId { get; set; }
        public string GroupingId { get; set; }
        public string Adjustments { get; set; }
        public string SalesChannel { get; set; }
        public string TableName { get; set; }
        public string StaffName { get; set; }
        public string Name { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public string ItemPreparationArea { get; set; }
        public string ItemPackageId { get; set; }
        public string ItemPackage { get; set; }
        public string ItemParentId { get; set; }
        public string ItemParent { get; set; }
        public string ItemClass { get; set; }
        public decimal Amount { get; set; }
        public double Quantity { get; set; }
        public double OriginalQuantity { get; set; }
        public decimal PkgQty { get; set; }
        public string ItemStatus { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public string RejectReason { get; set; }
        public bool IsSplitOrder { get; set; }
        public bool IsSplitItem { get; set; }
        public string DiscountCode { get; set; }
        public decimal DiscountAmount { get; set; }
        public int PrepTime { get; set; }
        
    }

    public class GetKdsItemOrderDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string RevenueCenterId { get; set; }
        public string ItemId { get; set; }
        public string OrderId { get; set; }
        public string GroupingId { get; set; }
        public string Adjustments { get; set; }
        public int PrepTime { get; set; }
        public string Name { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public string ItemPreparationArea { get; set; }
        public string ItemPackageId { get; set; }
        public string ItemPackage { get; set; }
        public string ItemParentId { get; set; }
        public string ItemParent { get; set; }
        // public string ItemClass { get; set; }
        public decimal Amount { get; set; }
        public double Quantity { get; set; }
        public double OriginalQuantity { get; set; }
        public decimal PkgQty { get; set; }
        public string ItemStatus { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set;}
        //public string RejectReason { get; set; }
        
    }


    public class GetReportItemOrderDto
    {
        public string Id { get; set; }
        public string ItemId { get; set; }

        public string OrderId { get; set; }
        public string Name { get; set; }

        public string ItemPreparationAreaId { get; set; }
        public string ItemPackageId { get; set; }
        public string ItemParentId { get; set; }
        public string ItemRecipeId { get; set; }

        public decimal Amount { get; set; }
        public double Quantity { get; set; }
        public string ItemStatus { get; set; }

    }
    public class GetDiscountReportItemOrderDto
    {
        public string Id { get; set; }
        public string ItemId { get; set; }

        public string OrderId { get; set; }
        public string Name { get; set; }

        public string ItemPreparationAreaId { get; set; }
        public string ItemPackageId { get; set; }
        public string ItemParentId { get; set; }
        public string ItemRecipeId { get; set; }

        public decimal Amount { get; set; }
        public double Quantity { get; set; }
        public string ItemStatus { get; set; }
        public string DiscountCode { get; set; }

    }

    public class AddItemVendorDto
    {
        public string VendorId { get; set; }
        //public string ItemId { get; set; }
    }

    public class GetItemVendorDto
    {
        public string VendorId { get; set; }
        public string VendorName {get; set;}
        public string ItemId { get; set; }
    }

    public class AddRecipeItemDto
    {
        public string ItemId { get; set; }
        public decimal Quantity { get; set; }
        public string UnitOfMeasure { get; set; }
      
    }

    public class GetRecipeItemDto
    {
        public string ItemId { get; set; }
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public string UnitOfMeasurementId { get; set;} 
    }

    public class RemoveItemFromOrderDto
    {
        public string ItemId { get; set; }
        public string ItemPackageId { get; set; }
        public string ItemParentId { get; set; }
        public string ItemRecipeId { get; set; }
        public string DeletedById { get; set; }
        public string DeleteReason { get; set; }
    }

    public class RejectItem
    {
        public string ItemOrderId {get; set;}

        [StringLength(maximumLength:25)]
        public string RejectReason {get; set;}
    }
}

