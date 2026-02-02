using System;
namespace Entities.DataTransferObjects
{
    public class AddItemParentDto
    {
        public string RevenueCenterId { get; set; }
        public string UnitOfMeasurementId { get; set; }
        //public string VendorId { get; set; }
        public string Name { get; set; }
        public string ItemGroup { get; set; }
        public string ItemClassId { get; set; }
        public string ItemType { get; set; }
        //public string ItemPreparationAreaId { get; set; }
        //public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ImageUrl { get; set; }
        public string SlideImage { get; set; }
        //public string ImageAltText { get; set; }
        public List<AddParentItemDto> Items { get; set; }
        public List<AddParentRecipeDto> ParentRecipes { get; set; }
    }

   public class AddParentRecipeDto
    {
        public string ItemRecipeId { get; set; }
        public int Quantity { get; set; }
        // public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ItemPreparationAreaId { get; set; }
    }

    public class AddParentItemDto
    {
        public string ItemId { get; set; }
        public string ItemPreparationAreaId { get; set; }
        // public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }
    }

    public class ParentToRevDto
    {
        public string RestaurantId { get; set; }
        public string RevenueCenterId { get; set; }
    }

    public class GetParentItemDto
    {
        public string ItemId { get; set; }
        public string ItemClassId { get; set; }
        public string ItemName { get; set; }
        public string ItemGroup { get; set; }
        public string ItemPreparationAreaId { get; set; }
        //public string Quantity { get; set;}
        //public GetSimpleItemDto Item { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public List<GetRecipeParentDto> RecipeParents { get; set; }
    }

    public class GetItemParentDto
    {
        public string Id { get; set; }
        public List<GetParentRevenueCenterDto> RevenueCenters { get; set; }
        public List<GetItemParentSourceDto> ParentSources { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public int Unit { get; set; } 
        //public string VendorId { get; set; }
        public string Name { get; set; }
        public string ItemType { get; set; }
        public string ItemGroup { get; set; }
        public GetItemClassDto ItemClass { get; set; }
        public string ToppingClassId { get; set; }
        public bool ToppingRequired { get; set; }
        //public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public bool InnerPrice { get; set; }
        //public string ItemPreparationAreaId { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set;}
        //public string ImageAltText { get; set; }
        public DateTime DateCreated { get; set; }
        public List<GetParentItemDto> ItemsInParent { get; set; }
        public List<GetSimpParentRecipeDto> ParentRecipes { get; set; }
        public List<GetParSlideImageDto> ParentSlideImages { get; set; }
        public bool IsActive { get; set; }
    }

    public class GetParentRecipeDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public int Unit { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public GetPOSItemRecipeDto ItemRecipe { get; set; }
        public int Quantity { get; set; }
        
    }

    public class GetSimpParentRecipeDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Unit { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ItemRecipeId { get; set; } 
        public string ItemRecipe { get; set; }
        public string ItemPreparationAreaId { get; set; }
        //public GetSimpleItemRecipeDto ItemRecipe { get; set; }
        public int Quantity { get; set; }
        
    }

    public class GetSimpleItemParentDto
    {
        public string Id { get; set; }
        public string ItemParentId { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public bool InnerPrice { get; set; }
        public string Description { get; set;}
        public List<GetParentItemDto> ItemsInParent { get; set; }
        public List<GetParentRecipeDto> ParentRecipes { get; set; }
        public string ItemGroup { get; set; }
        
    }

    public class GetDiscountItemParentDto
    {
        public string Id { get; set; }
        public List<GetParentRevenueCenterDto> RevenueCenters { get; set; }
        public string Name { get; set; }
        //public string ItemPreparationAreaId { get; set; }
        //public string ItemType { get; set; }
        public string ItemGroup { get; set; }
        public List<GetParentItemDto> ItemsInParent { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string ToppingClassId { get; set; }
        public string ToppingClass{ get; set; }
        public bool ToppingRequired { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal PlPercent { get; set; }
        public bool InnerPrice { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set;}
        public GetDiscPrtDto Discount { get; set; }
        public List<GetSimpParentRecipeDto> ParentRecipes { get; set; }
        public bool IsActive { get; set; }
        
    }

    public class GetSimplifiedItemParentDto
    {
        public string Id { get; set; }
        public List<GetParentRevenueCenterDto> RevenueCenters { get; set; }
        public string Name { get; set; }
        //public string ItemPreparationAreaId { get; set; }
        //public string ItemType { get; set; }
        public string ItemGroup { get; set; }
        public List<GetParentItemDto> ItemsInParent { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal PlPercent { get; set; }
        public bool InnerPrice { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set;}
        public List<GetSimpParentRecipeDto> ParentRecipes { get; set; }
        public bool IsActive { get; set; }
        
    }

    public class GetOfficeItemParentDto
    {
        public string Id { get; set; }
        //public List<GetParentRevenueCenterDto> RevenueCenters { get; set; }
        public string Name { get; set; }
        //public string ItemPreparationAreaId { get; set; }
        //public string ItemType { get; set; }
        public string ItemGroup { get; set; }
        public List<GetParentItemDto> ItemsInParent { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public decimal SellingPrice { get; set; }
        public bool InnerPrice { get; set; }
        public string ImageUrl { get; set; }
        //public List<GetSimpParentRecipeDto> ParentRecipes { get; set; }
        public bool IsActive { get; set; }
        
    }

    public class GetParSlideItemDto
    {
        public string Id { get; set; }
        public string ItemGroup { get; set; }
        public List<GetParSlideImageDto> ParentSlideImages { get; set; }
        public string SlideImage { get; set; }
        
        
    }

    public class MigParentImages
    {
        public List<AddSlideImageDto> Images { get; set; }

        
    }

    public class GetDiscPrtDto
    {
        public string UseType { get; set; }
        public string Id { get; set; }
        public string Code { get; set; }

        public decimal Value { get; set; }
        public DateTime? ExpiryDate { get; set; }
       
    }


    public class UpdateParentItemDto
    {
        public string Name { get; set; }
        public string ItemClassId { get; set; }
        //public decimal Tax { get; set; }
        //public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public bool InnerPrice { get; set; }
        public string ImageUrl { get; set; }
        public string SlideImage { get; set; }
        public string Description { get; set;}
        public string ToppingClassId { get; set; }
        public bool ToppingRequired { get; set; }
        public List<AddItemRevenueCenterDto> RevenueCenters { get; set; }
        public List<AddItemPackageSourceDto> ParentSources { get; set; }

        //public bool IsActive { get; set; }
    }
}


