using System;
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddItemPackageDto
    {
        public string RevenueCenterId { get; set; }
        public string Name { get; set; }
        public string ItemType { get; set; }
        public string ItemGroup { get; set; }
        public string ItemClassId { get; set; }
        public string UnitOfMeasurementId { get; set; }
        //public string VendorId { get; set; }
       //public string ItemPreparationAreaId { get; set; }
        //public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ImageUrl { get; set; }
        public string SlideImage { get; set; }
        //public string ImageAltText { get; set; }
        public List<AddItemPackageSourceDto> PackageSources { get; set; }
        public List<AddPackageItemDto> Items { get; set; }
        public List<AddPackageParentItemDto> ParentItems { get; set; }
        public List<AddPackageRecipeItemDto> PackageRecipes { get; set; }
        //public List<string> SourceIds { get; set; }
    }

    public class GetItemPackageDto
    {
        public string Id { get; set; }
        public List<GetPackageRevenueCenterDto> RevenueCenters { get; set; }
        public string Name { get; set; }
        public string ItemType { get; set; }
        public string ItemGroup { get; set; }
        public GetItemClassDto ItemClass { get; set; }        
        public string UnitOfMeasurementId { get; set; }
        //public string VendorId { get; set; }
        //public string ItemPreparationAreaId { get; set; }
        public int Unit { get; set; } 
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set;}
        //public string ImageAltText { get; set; }
        //public List<GetItemSource> ItemPackageSources { get; set; }
        public List<GetItemPackageSourceDto> PackageSources { get; set; }
        public List<GetPackageItemDto> Items { get; set; }
        public List<GetPackageParentItemDto> ParentItems { get; set; }
        public List<GetPkgSlideImageDto> PackageSlideImages { get; set; }
        public List<GetSimpPackageRecipeItemDto> PackageRecipes { get; set; }

        public bool IsActive { get; set; }
    }

    public class GetPkgSlideItemDto
    {
        public string Id { get; set; }
        public string ItemGroup { get; set; }
        public List<GetPkgSlideImageDto> ParentSlideImages { get; set; }
        public string SlideImage { get; set; }
        
        
    }

    public class GetDiscountItemPackageDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal PlPercent { get; set; }
        public List<GetPackageRevenueCenterDto> RevenueCenters { get; set; }
        public GetDiscPkgDto Discount { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string ToppingClassId { get; set; }
        public string ToppingClass{ get; set; }
        public bool ToppingRequired { get; set; }
        public string ItemGroup { get; set; }
        public string ImageUrl { get; set; }
       //public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ItemPreparationArea { get; set; }
        public string Description { get; set;}
        public List<GetPackageItemDto> Items { get; set; }
        public List<GetPackageParentItemDto> ParentItems { get; set; }
        public List<GetSimpPackageRecipeItemDto> PackageRecipes { get; set; }
        public bool IsActive {get; set;}
    }

    public class GetSimplifiedItemPackageDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal PlPercent { get; set; }
        public List<GetPackageRevenueCenterDto> RevenueCenters { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string ItemGroup { get; set; }
        public string ImageUrl { get; set; }
       //public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ItemPreparationArea { get; set; }
        public string Description { get; set;}
        public List<GetPackageItemDto> Items { get; set; }
        public List<GetPackageParentItemDto> ParentItems { get; set; }
        public List<GetSimpPackageRecipeItemDto> PackageRecipes { get; set; }
        public bool IsActive {get; set;}
    }

    public class GetOfficeItemPackageDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        //public List<GetPackageRevenueCenterDto> RevenueCenters { get; set; }
        public string ItemClass { get; set; }
        public string ItemGroup { get; set; }
       //public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        //public string ItemPreparationArea { get; set; }
        // public List<GetPackageItemDto> Items { get; set; }
        // public List<GetPackageParentItemDto> ParentItems { get; set; }
        // public List<GetSimpPackageRecipeItemDto> PackageRecipes { get; set; }
        public bool IsActive {get; set;}
    }

    public class AddPackageItemDto
    {
        [Required]
        public string ItemId { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public int Quantity { get; set; }
        //public decimal PkgQty { get; set; }
        public decimal SellingPrice { get; set; }
    }

    public class AddPackageParentItemDto
    {
        public string ItemParentId { get; set; }
        public int Quantity { get; set; }
        // public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
    }

     public class AddPackageRecipeItemDto
    {
        public string ItemRecipeId { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public int Quantity { get; set; }
        // public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
    }

    public class GetPackageItemDto
    {
        public string Name { get; set; }
        public string Id { get; set; }
        public string ItemClassId { get; set; }
        //public string ItemId { get; set; }
        //public GetSimpleItemDto Item { get; set; }
        public int Unit { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int Quantity { get; set; }
        //public decimal PkgQty { get; set; }
        public decimal Limit { get; set; }
        public decimal BaseUnit { get; set; }

        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public string ItemGroup { get; set; }
        public int ItemUnit { get; set; }
        public List<GetRecipeParentDto> RecipeParents { get; set; }
        //public List<GetItemSource> ItemSources { get; set; }
    }

    public class GetPackageParentItemDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Unit { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }

        //public string ItemParentId {get; set;}
        public GetSimpleItemParentDto ItemParent { get; set; }
        public int Quantity { get; set; }
        
    }

    public class GetPackageRecipeItemDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Unit { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public GetSimpleItemRecipeDto ItemRecipe { get; set; }
        public int Quantity { get; set; }
        
    }

    public class GetSimpPackageRecipeItemDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public int Unit { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ItemRecipeId { get; set; } 
        public string ItemRecipe { get; set; }
        //public GetSimpleItemRecipeDto ItemRecipe { get; set; }
        public int Quantity { get; set; }
        
    }

    public class MigPackageImages
    {
        public List<AddSlideImageDto> Images { get; set;}
        
    }

    public class GetDiscPkgDto
    {
        public string UseType { get; set; }
        public string Id { get; set; }
        public string Code { get; set; }
        public decimal Value { get; set; }
        public DateTime? ExpiryDate { get; set; }
       
    }



    public class UpdatePackageItemDto
    {
        public string Name { get; set; }
        public string ItemClassId { get; set; }
         public string ToppingClassId { get; set; }
        public bool ToppingRequired { get; set; }
        //public int Unit { get; set; } = 1;
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ImageUrl { get; set; }
        public string SlideImage { get; set; }
        public string Description { get; set;}
        public List<AddItemPackageSourceDto> PackageSources { get; set; }
        public List<AddItemRevenueCenterDto> RevenueCenters { get; set; }
        //public bool IsActive { get; set; }
    }

}

