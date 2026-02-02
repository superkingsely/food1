using System;
namespace Entities.DataTransferObjects
{
    public class AddItemRecipeDtoV2
    {
        public string Name { get; set; }

        public string ImageUrl { get; set; }

        public List<AddItemRevenueCenterDto> RevenueCenters { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public List<AddRevCenterAreaDto> PreparationAreas { get; set; }
        public int Unit { get; set; } 
        public List<AddItemRecipeSourceDto> Sources { get; set; }
        public List<AddRecipeItemDto> ItemsInRecipe { get; set; }
        public List<CreateRecipeItemComponentDto> RecipeComponents { get; set; }
        
        public string RestaurantId { get; set; }
        public string TaxId {get; set;}

        public string ItemClassId { get; set; }

        public string ItemType { get; set; }

        public string ItemGroup { get; set; }

        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }
    }

    public class GetItemRecipeDtoV2
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string ImageUrl { get; set; }

        public GetItemClassDto ItemClass { get; set; }
        public List<GetRecipeRevenueCenterDto> RevenueCenters { get; set; }
        public List<GetRecipeAreaDto> PreparationAreas { get; set; }

        public string ItemType { get; set; }

        public string ItemGroup { get; set; }
        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }

        public string UnitOfMeasurementId { get; set; }
        public int Unit { get; set; } 
        public List<GetRecipeItemDto> ItemsInRecipe { get; set; }
        public List<GetItemRecipeSourceDto> Sources { get; set; }
        public string TaxId {get; set;}
        public bool IsActive {get; set;}
    }
    public class GetSimpleItemRecipeDtoV2
    {
       public string Id { get; set; }
        public decimal CostPrice { get; set; }
        public List<GetRecipeAreaDto> PreparationAreas { get; set; }
        public List<GetRecipeItemDto> ItemsInRecipe { get; set; }
        
    }

    public class GetSimplifiedItemRecipeDtoV2
    {
        public string Id { get; set; }
        public string Name { get; set; }
        //public string RevenueCenter { get; set; }
        public decimal CostPrice { get; set; }
        public List<GetRecipeRevenueCenterDto> RevenueCenters { get; set; }
        public List<GetRecipeAreaDto> PreparationAreas { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string ItemType { get; set; }
        public string ItemGroup { get; set; }
        public decimal SellingPrice { get; set; }
        public int Unit { get; set; } 
        public bool IsActive {get; set;}
        //public List<GetRecipeItemDto> ItemsInRecipe { get; set; }
        
    }

    public class GetOfficeItemRecipeDtoV2
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<GetRecipeRevenueCenterDto> RevenueCenters { get; set; }
       // public string ItemPreparationAreaId { get; set; }
        //public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        //public string ItemType { get; set; }
        public string ItemGroup { get; set; }
        public decimal SellingPrice { get; set; }
        //public int Unit { get; set; } 
        public bool IsActive {get; set;}
        //public List<GetRecipeItemDto> ItemsInRecipe { get; set; }
        
    }

    public class UpdateItemRecipeDtoV2
    {
        public string Name { get; set; }

        public string RevenueCenterId { get; set; }

        public string ItemClassId { get; set; }

        public string ItemType { get; set; }

        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }
        public List<AddItemRecipeSourceDto> Sources { get; set; }

    }

}


