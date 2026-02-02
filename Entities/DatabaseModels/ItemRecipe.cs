using System;
namespace Entities.DatabaseModels
{
    public class ItemRecipe : DbEntity
    {
        public List<RecipeRevenueCenter> RevenueCenters { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }
        public string Name { get; set; }
        public int Unit { get; set; } 
        public string ItemType { get; set; }
        public string ItemGroup { get; set; }
        public string ItemClassId { get; set; }
        public ItemClass ItemClass { get; set; }
        public List<RecipeArea> PreparationAreas { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ImageUrl { get; set; }
        public List<RecipeItem> ItemsInRecipe { get; set; }
        public List<ItemRecipeSource> Sources { get; set; }
        public List<ItemRecipeComponent> Components { get; set; }
        public Tax Tax {get; set;}
        public string TaxId {get; set;}
        public Restaurant Restaurant { get; set; }
        public string RestaurantId { get; set; }

    }

  
    public class RecipeItem : DbEntity
    {
        public string ItemId { get; set; }
        public Item Item { get; set; }
        public string ItemRecipeId { get; set; }
        public ItemRecipe ItemRecipe { get; set; }

        public string Name {get; set;}

        public decimal Quantity { get; set; }

        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasure { get; set; }

    }
}

