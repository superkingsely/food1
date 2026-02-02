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
    public class AddItemDtoV2
    {
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string ImageUrl { get; set; }
        public string SlideImage { get; set;}
        public bool IsVariablePrice { get; set; }
        public bool HasRecipeParents { get; set; } 
        public string Description { get; set; }
        public List<AddRevCenterAreaDto> PreparationAreas { get; set; }

        public List<AddItemRevenueCenterDto> RevenueCenters { get; set; }

        public string UnitOfMeasurementId { get; set; }
        public string InventoryUOMId { get; set; }
        public List<AddItemLocationDto> StoreLocations { get; set; }

        public int Unit { get; set; } 
        //public int MaxQty { get; set; }
        public decimal BaseUnit { get; set; }
        public decimal Limit { get; set; }
        public int PrepTime { get; set; }
        public bool IsTransformable { get; set; }

        public List<AddItemVendorDto> Vendors { get; set; }

        public List<AddItemSourceDto> Sources { get; set; }

        public List<CreateItemComponentDto> Components { get; set; }
        public List<AddRecipeParentDto> RecipeParents { get; set; }

        public double ReorderLevel { get; set; }

        public string RestaurantId { get; set; }

        public string TaxId {get; set;}

        public string ItemClassId { get; set; }
        public string ToppingClassId { get; set; }
        public bool ToppingRequired { get; set; }

        public string ItemType { get; set; }

        public string ItemGroup { get; set; }

        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }


    }

    public class ItemToRevsDto
    {
        public string RestaurantId {get; set;}
        public string RevenueCenterId { get; set; }
        public string PreparationAreaId { get; set; }
        public string StoreLocationId { get; set;}

    }

    public class AddRecipeParentDto
    {
        public string ItemParentId { get; set; }
        public decimal MaxQty { get; set; }
        public decimal Quantity { get; set; }
        public decimal SellingPrice { get; set; }
    }

    public class GetItemDtoV2
    {
        public string Id { get; set; }

        public string Name { get; set; }
        public string ShortName { get; set; }
        public int PrepTime { get; set; }

        public string ImageUrl { get; set; }
        public List<GetRevCenterAreaDto> PreparationAreas { get; set; }

        public List<GetItemRevenueCenterDto> RevenueCenters { get; set; }

        public List<GetItemLocationDto> StoreLocations { get; set; }

        public GetItemClassDto ItemClass { get; set; }
        public string ToppingClassId { get; set; }
        public string ToppingClass { get; set; }
        public bool ToppingRequired { get; set; }
        public string ItemType { get; set; }

        public string ItemGroup { get; set; }

        public decimal CostPrice { get; set; }
       
        public string UnitOfMeasurementId { get; set; }
        public string InventoryUOMId { get; set; }
        public string InventoryUOM { get; set; }

        public int Unit { get; set; }
        //public int MaxQty { get; set; }
        public decimal BaseUnit { get; set; }
        public decimal Limit { get; set; }
        public string Description { get; set; }
        public bool IsTransformable { get; set; }

        public List<GetItemVendorDto> Vendors { get; set; }

        public List<GetItemSourceDto> Sources { get; set; }
        public List<GetItemComponentDto> Components { get; set; }
        public List<GetRecipeParentDto> RecipeParents { get; set; }
        public List<GetSlideImageDto> SlideImages { get; set; }

        public string TaxId {get; set;}
        public bool IsVariablePrice { get; set; }

        public bool IsActive {get; set;}
    }

    public class GetItemDtoLite
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<GetItemRevenueCenterLite> RevenueCenters { get; set; }
        public string ItemGroup { get; set; }
        public List<GetRecipeParentDtoLite> RecipeParents { get; set; }
        public bool IsActive {get; set;}
    }


    public class GetTotalItemDtoV2
    {
        public string Id { get; set; }
        public bool HasRecipeParents { get; set; }
        public string Name { get; set; }

        public string ImageUrl { get; set; }
        public List<GetRevCenterAreaDto> PreparationAreas { get; set; }

        public List<GetItemRevenueCenterDto> RevenueCenters { get; set; }

        public List<GetItemLocationDto> StoreLocations { get; set; }

        public GetItemClassDto ItemClass { get; set; }
        public string ItemType { get; set; }

        public string ItemGroup { get; set; }

        public decimal CostPrice { get; set; }

        public string UnitOfMeasurementId { get; set; }

        public int Unit { get; set; }
        //public int MaxQty { get; set; }
        public decimal BaseUnit { get; set; }
        public decimal Limit { get; set; }

        public List<GetItemVendorDto> Vendors { get; set; }

        public List<GetItemSourceDto> Sources { get; set; }
        public List<GetItemComponentDto> Components { get; set; }
        public List<GetRecipeParentDto> RecipeParents { get; set; }

        public string TaxId { get; set; }
        public bool IsVariablePrice { get; set; }

        public bool IsActive { get; set; }
    }

    public class GetSimplifiedItemDtoV2
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string RevenueCenterId { get; set; }
        //public string RestaurantId { get; set; }

        public string RevenueCenter { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal PlPercent { get; set; }
        public List<GetItemRevenueCenterDto> RevenueCenters { get; set; }
        public decimal CostPrice { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string ToppingClassId { get; set; }
        public string ToppingClass { get; set; }
        public string ItemGroup { get; set; }
        public string Description { get; set; }
        public List<GetRevCenterAreaDto> PreparationAreas { get; set; }
        public List<GetRecipeParentDto> RecipeParents { get; set; }
        public List<GetItemSourceDto> Sources { get; set; }
        public string ImageUrl { get; set; }
        public string SlideImage { get; set; }
        public string TaxId {get; set;}
        public int Unit { get; set; } 
        public string UnitOfMeasure { get; set; }
        //public int MaxQty { get; set; }
        public decimal BaseUnit { get; set; }
        public decimal Limit { get; set; }
        public bool HasRecipeParents { get; set; } 
        public bool IsVariablePrice { get; set; }
       
    }

    public class GetDiscountItemDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string RevenueCenterId { get; set; }
        //public string RestaurantId { get; set; }

        public string RevenueCenter { get; set; }
        public decimal SellingPrice { get; set; }
        public List<GetItemRevenueCenterDto> RevenueCenters { get; set; }
        public decimal CostPrice { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string ToppingClassId { get; set; }
        public string ToppingClass { get; set; }
        public bool ToppingRequired { get; set; } 
        public string ItemGroup { get; set; }
        public string Description { get; set; }
        public List<GetRevCenterAreaDto> PreparationAreas { get; set; }
        public List<GetRecipeParentDto> RecipeParents { get; set; }
        public List<GetItemSourceDto> Sources { get; set; }
        public string ImageUrl { get; set; }
        public string SlideImage { get; set; }
        public string TaxId {get; set;}
        public int Unit { get; set; } 
        public string UnitOfMeasure { get; set; }
        //public int MaxQty { get; set; }
        public decimal BaseUnit { get; set; }
        public decimal Limit { get; set; }
        public bool HasRecipeParents { get; set; } 
        public bool IsVariablePrice { get; set; }
        // public string DiscountCodeId { get; set;}
        // public decimal DiscountPercent { get; set; }
        public GetDiscitemDto Discount { get; set; }
       
    }

    public class GetDiscitemDto
    {
        public string UseType { get; set; }
        public string Id { get; set; }
        public string Code { get; set; }

        public decimal Value { get; set; }
        public DateTime? ExpiryDate { get; set; }
       
    }

    public class GetSlideShowDto
    {
        public string Id { get; set; }
        public string ItemGroup { get; set; }
        public List<GetSlideImageDto> SlideImages { get; set; }
        public string SlideImage { get; set; }
       
    }

    public class GetOfficeItemDtoV2
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool HasRecipeParents { get; set; } 
        public string ImageUrl { get; set; }
        public string SellingPrice { get; set; }
        //public List<GetItemRevenueCenterDto> RevenueCenters { get; set; }
        //public List<GetItemLocationDto> StoreLocations { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal CostPrice { get; set; }
        public string ItemGroup { get; set; }
        public bool IsActive {get; set;}
       
    }

    public class SearchByName
    {
        public string Id { get; set; }
        public string Name { get; set; }
        //public string Description { get; set; }
        public bool HasRecipeParents { get; set; } 
       //public string ImageUrl { get; set; }
        public string SellingPrice { get; set; }
        //public List<GetItemRevenueCenterDto> RevenueCenters { get; set; }
        //public List<GetItemLocationDto> StoreLocations { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasure { get; set; }
        public string InventoryUOMId { get; set; }
        public string InventoryUOM { get; set; }
        public decimal CostPrice { get; set; }
        public string ItemGroup { get; set; }
        public bool IsActive {get; set;}
       
    }

    public class GetStockItemsDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string UnitOfMeasure { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public decimal CostPrice { get; set; }
        public bool IsTransformable { get; set; }
        public List<GetStockItemRevenueCenterDto> RevenueCenters { get; set; }
        public List<GetItemComponentDto> Components { get; set; }
       
    }
    public class GetMultipleItemDtoV2
    {
        public string Id { get; set; }
        public string Name { get; set; }
        //public List<GetItemRevenueCenterDto> RevenueCenters { get; set; }
        public List<GetItemLocationDto> StoreLocations { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string ItemGroup { get; set; }
        public bool IsVariablePrice { get; set; }
        //public int MaxQty { get; set; }
        public decimal BaseUnit { get; set; }
        public decimal Limit { get; set; }
        public bool HasRecipeParents { get; set; } 
        public bool IsActive {get; set;}
       
    }

    public class GetRecipeParentDto
    {
        public string Id { get; set; }
        public string ItemParentId { get; set; }
        public string Name { get; set; }
        public int Unit { get; set; }
        public decimal CostPrice { get; set; }
        public string ItemGroup { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal Quantity { get; set; }
        public decimal MaxQty { get; set; }
        public string UnitOfMeasure { get; set; }
        public GetSimpleItemParentDto ItemParent { get; set; }
        
        
    }
    
    public class GetRecipeParentDtoLite
    {
        public string Id { get; set; }
        public string Name { get; set; }
        
        public decimal SellingPrice { get; set; }
        public decimal Quantity { get; set; }
       
        //public GetSimpleItemParentDto ItemParent { get; set; }
        
        
    }

    public class GetMenuItemDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Restaurant { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string ItemClass { get; set; }
        public decimal SellingPrice { get; set; }
        //public bool IsActive {get; set;}

    }

    public class UpdateItemDtoV2
    {
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Description { get; set; }
        public string ItemClassId { get; set; }
        public string ItemType { get; set; }
        public string ToppingClassId { get; set; }
        public decimal CostPrice { get; set; }
        public string TaxId {get; set;}
        public bool IsVariablePrice { get; set; }
        public bool HasRecipeParents { get; set; } 
        //public int MaxQty { get; set; }
        public decimal BaseUnit { get; set; }
        public decimal Limit { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public double Unit { get; set; }
        public string InventoryUOMId { get; set; }
        public string ImageUrl { get; set; }
        public string SlideImage { get; set;}
        public int PrepTime { get; set; }
        public bool IsTransformable { get; set; }
        public bool ToppingRequired { get; set; }
        public List<AddItemSourceDto> Sources { get; set; }
        public List<AddItemRevenueCenterDto> RevenueCenters { get; set; }
        public List<AddItemLocationDto> StoreLocations { get; set; }
        public List<AddRevCenterAreaDto> PreparationAreas { get; set; }
        public List<CreateItemComponentDto> Components { get; set; }
        public List<AddRecipeParentDto> RecipeParents { get; set; }

    }

    public class MigUpdateItemDtoV2
    {
    
        //public string SlideImage { get; set;}
        public List<AddSlideImageDto> Images {get; set;}

    }

    public class UploadUOM 
    {
        public string RestaurantId { get; set; }
        public string Name { get; set; }
        public string Uom { get; set; }

    }

    public class CheckUOM 
    {
        public string Name { get; set; }
        public string IUom { get; set; }
        public string CurrentUom { get; set; }
        public string ChangeUom { get; set; }


    }

    public class GetNonDiscItemDto 
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ItemGroup { get; set; }
        public decimal SellingPrice { get; set; }


    }
}
