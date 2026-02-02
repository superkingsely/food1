using Entities.DatabaseModels;

namespace Entities.DatabaseModels
{
    public class ItemPackage : DbEntity
    {
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public List<PackageRevenueCenter> RevenueCenters { get; set; }

        public string Name { get; set; }

        public string ItemType { get; set; }

        public string ItemGroup { get; set; }

        public string ItemClassId { get; set; }
        public ItemClass ItemClass { get; set; }
        public ItemClass ToppingClass { get; set; }
        public string ToppingClassId { get; set; }
        public bool ToppingRequired { get; set; }

        // public ItemPreparationArea ItemPreparationArea { get; set; }
        // public string ItemPreparationAreaId { get; set; }
        public int Unit { get; set; } 
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ImageUrl { get; set; }
        public string SlideImage { get; set; }
        public string Description { get; set;}
        //public string ImageAltText { get; set; }
        public List<ItemPackageSource> PackageSources { get; set; }

        public List<PackageItem> Items { get; set; }
        public List<PackageParentItem> ParentItems { get; set; }
        public List<PackageRecipeItem> PackageRecipes { get; set; }
        public List<PackageSlideImage> PackageSlideImages { get; set; }
        //public List<ItemPackageSource> Sources { get; set; }

        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }
        // public string VendorId { get; set; }
        // public Vendor Vendor { get; set; }


    }

    public class PackageRecipeItem : DbEntity
    {
        public string Name { get; set; }
        public decimal SellingPrice { get; set; }
        public string ItemRecipeId { get; set; }
        public ItemRecipe ItemRecipe { get; set; }
        public ItemPreparationArea ItemPreparationArea { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public int Unit { get; set; }

        public int Quantity { get; set; } 

        public string ItemPackageId { get; set; }
        public ItemPackage ItemPackage { get; set; }
    }

    public class PackageParentItem : DbEntity
    {
        public string Name { get; set; }
        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }

        public string ItemParentId { get; set; }
        public ItemParent ItemParent { get; set; }
        public int Unit { get; set; }

        public int Quantity { get; set; } 

        public string ItemPackageId { get; set; }
        public ItemPackage ItemPackage { get; set; }
    }

    public class PackageItem : DbEntity
    {
        public string Name { get; set; }
        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }

        public string ItemId { get; set; }
        public Item Item { get; set; }
        
        public ItemPreparationArea ItemPreparationArea { get; set; }
        public string ItemPreparationAreaId { get; set; }

        public int Quantity { get; set; } 
        //public decimal PkgQty { get; set; }
        public int Unit { get; set; }

        public string ItemPackageId { get; set; }
        public ItemPackage ItemPackage { get; set; }
    }
}