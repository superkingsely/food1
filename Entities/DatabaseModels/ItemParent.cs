using System;
namespace Entities.DatabaseModels
{
    public class ItemParent : DbEntity
    {
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public List<ParentRevenueCenter> RevenueCenters { get; set; }
        public List<ItemParentSource> ParentSources { get; set; }

        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        public string Name { get; set; }
        public int Unit { get; set; } 

        public string ItemType { get; set; }

        public string ItemGroup { get; set; }

        public string ItemClassId { get; set; }
        public ItemClass ItemClass { get; set; }
        public ItemClass ToppingClass { get; set; }
        public string ToppingClassId { get; set; }

        // public ItemPreparationArea ItemPreparationArea { get; set; }
        // public string ItemPreparationAreaId { get; set; }

        //public decimal Tax { get; set; }

        //public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ImageUrl { get; set; }
        public string SlideImage { get; set; }
        public bool InnerPrice { get; set; }
        public string Description { get; set;}
        public bool ToppingRequired { get; set; }
        //public string ImageAltText { get; set; }

        public List<ItemParentBody> ItemsInParent { get; set; }
        public List<ParentSlideImage> ParentSlideImages { get; set; }
        public List<ParentRecipe> ParentRecipes { get; set; }

    }

  
    public class ItemParentBody : DbEntity
    {
        public string ItemId { get; set; }
        public Item Item { get; set; }
        public string ItemParentId { get; set; }
        public ItemParent ItemParent { get; set; }
        public ItemPreparationArea ItemPreparationArea { get; set; }
        public string ItemPreparationAreaId { get; set; }

        //the price of each item would be here
        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }
    }

    public class ParentRecipe : DbEntity
    {
        public string Name { get; set; }
        public decimal SellingPrice { get; set; }

        public ItemPreparationArea ItemPreparationArea { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public string ItemRecipeId { get; set; }
        public ItemRecipe ItemRecipe { get; set; }
        public int Unit { get; set; }

        public int Quantity { get; set; } 

        public string ItemParentId { get; set; }
        public ItemParent ItemParent { get; set; }
    }
}

