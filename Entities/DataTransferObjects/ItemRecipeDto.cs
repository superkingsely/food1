using System;
namespace Entities.DataTransferObjects
{
    public class AddItemRecipeDto
    {
        public string Name { get; set; }

        public string ImageUrl { get; set; }

        //public string ImageAltText { get; set; }

        public string RevenueCenterId { get; set; }
        //public string SalesTaxId {get; set;}

        public string UnitOfMeasurementId { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public int Unit { get; set; } 
        public List<AddItemRecipeSourceDto> Sources { get; set; }
        public List<AddRecipeItemDto> ItemsInRecipe { get; set; }
        
        public string RestaurantId { get; set; }
        public string TaxId {get; set;}

        public string ItemClassId { get; set; }

        public string ItemType { get; set; }

        public string ItemGroup { get; set; }

        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }
    }
     public class GetItemRecipeDto
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string ImageUrl { get; set; }
        public GetRevenueCenterDto RevenueCenter { get; set; }

        public GetItemClassDto ItemClass { get; set; }

        public string ItemType { get; set; }

        public string ItemGroup { get; set; }
        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }
        public string ItemPreparationAreaId { get; set; }


        public string UnitOfMeasurementId { get; set; }
        public int Unit { get; set; } 
        public List<GetRecipeItemDto> ItemsInRecipe { get; set; }
        public List<GetItemRecipeSourceDto> Sources { get; set; }
        public string TaxId {get; set;}
        public bool IsActive {get; set;}
    }

    public class AddItemRecipeSourceDto
    {
      
        public string SourceId { get; set; }

    }
    public class GetSimpleItemRecipeDto
    {
        public string Id { get; set; }
        public decimal CostPrice { get; set; }
        //public List<GetRecipeRevenueCenterDto> RevenueCenters { get; set; }
        public List<GetRecipeAreaDto> PreparationAreas { get; set; }
        public List<GetRecipeItemDto> ItemsInRecipe { get; set; }
        
    }

    public class GetPOSItemRecipeDto
    {
        public string Id { get; set; }
        public decimal CostPrice { get; set; }
        //public List<GetRecipeRevenueCenterDto> RevenueCenters { get; set; }
        public List<GetRecipeAreaDto> PreparationAreas { get; set; }
       //public List<GetRecipeItemDto> ItemsInRecipe { get; set; }
        
    }

    public class GetSimplifiedItemRecipeDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<GetRecipeRevenueCenterDto> RevenueCenters { get; set; }
        public List<GetRecipeAreaDto> PreparationAreas { get; set; }
        public decimal CostPrice { get; set; }
        //public string ItemPreparationAreaId { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string ItemType { get; set; }
        public string ItemGroup { get; set; }
        public decimal SellingPrice { get; set; }
        public int Unit { get; set; } 
        public bool IsActive {get; set;}
        //public List<GetRecipeItemDto> ItemsInRecipe { get; set; }
        
    }

     public class GetOfficeItemRecipeDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        //public List<GetRecipeRevenueCenterDto> RevenueCenters { get; set; }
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

    public class GetItemRecipeSourceDto
    {
        public string SourceId { get; set; }

    }

    public class UpdateItemRecipeDto
    {
        public string Name { get; set; }

        // public string ImageUrl { get; set; }

        // public string ImageAltText { get; set; }

        public string RevenueCenterId { get; set; }

        public string ItemClassId { get; set; }

        public string ItemType { get; set; }

        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }
        public List<AddItemRecipeSourceDto> Sources { get; set; }

        //public ItemStatus ItemStatus { get; set; }
    }

}


