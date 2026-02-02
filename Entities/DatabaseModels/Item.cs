using System.ComponentModel.DataAnnotations;
using Entities.NonDbModels;

namespace Entities.DatabaseModels
{
    public class Item : DbEntity
    {
        public string Name { get; set; }

        [StringLength(maximumLength:13)]
        public string ShortName { get; set; }
        public string Description { get; set; }

        public double Unit { get; set; }

        public double ReorderLevel { get; set; }

        public string ImageUrl { get; set; }
        public string SlideImage { get; set; }

        public Tax Tax { get; set; }
        public string TaxId { get; set; }

        public List<ItemRevenueCenter> RevenueCenters { get; set; }

        public Restaurant Restaurant { get; set; }
        public string RestaurantId { get; set; }
        public List<ItemVendor> Vendors { get; set; }
        public List<ItemSource> Sources { get; set; }
        public List<RevCenterArea> PreparationAreas { get; set; }

        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }
        public string InventoryUOMId { get; set; }
        public UnitOfMeasurement InventoryUOM { get; set; }

        public ItemClass ItemClass { get; set; }
        public string ItemClassId { get; set; }

        public ItemClass ToppingClass { get; set; }
        public string ToppingClassId { get; set; }
        public bool ToppingRequired { get; set; }
       
        public List<ItemLocation> StoreLocations { get; set; }

        public string ItemType { get; set; }

        public string ItemGroup { get; set; }
   
        //public ItemStatus ItemStatus { get; set; }

        public decimal CostPrice { get; set; }


        public decimal SellingPrice { get; set; }

        public bool IsVariablePrice { get; set; } 
        public bool HasRecipeParents { get; set; } 
        //public int MaxQty { get; set; } = 1;
        public decimal BaseUnit { get; set; }
        public decimal Limit { get; set; }
        public int PrepTime { get; set; }
        public bool IsTransformable { get; set; } = false;
        public List<RecipeParent> RecipeParents { get; set; }
        public List<SlideImage> SlideImages { get; set; }
        public List<ItemComponent> Components { get; set; }
        //Non Db Relationship
        public ItemStock ItemStock { get; set; }
        //public List<ItemStoreLocation> ItemStores { get; set; }

    }

    public class ItemOrder : DbEntity
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public decimal Price { get; set; }
        public string GroupingId { get; set; }
        public ItemClass ItemClass { get; set; }
        public string ItemClassId { get; set; }
        public ItemPreparationArea ItemPreparationArea { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public Item Item { get; set; }
        public string ItemId { get; set; }
        public string ItemPackageId { get; set; }
        public ItemPackage ItemPackage { get; set; }
        public string ItemParentId { get; set; }
        public ItemParent ItemParent { get; set; }
        public string ItemRecipeId { get; set; }
        public ItemRecipe ItemRecipe { get; set; }
        public Order Order { get; set; }
        public string OrderId { get; set; }
        public string SalesChannel { get; set; }
        public ItemStatus ItemStatus { get; set; }
        public double Quantity { get; set; }
        //public double BaseUnit { get; set; }
        public double OriginalQuantity { get; set; }
        public decimal SellingPrice { get; set; }
        public bool IsRefunded { get; set; } = false;
        public string RejectReason { get; set; }
        public string DeletedById { get; set; }
        public Staff DeletedBy { get; set; }
        public bool IsSplitItem { get; set; } = false;
        public decimal PkgQty { get; set; }
        public DiscountCode Code {get; set;}
        public string CodeId { get; set;}
        public string DiscountCode {get; set;}
        public bool IsDiscounted { get; set; }
        public decimal DiscountAmount {get; set;}

    }

    public class PackageItemOrder : DbEntity
    {
        public string Name { get; set; }

        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }

        public ItemPreparationArea ItemPreparationArea { get; set; }
        public string ItemPreparationAreaId { get; set; }

        public RevenueCenter RevenueCenter { get; set; }
        public string RevenueCenterId { get; set; }

        public string ItemPackageId { get; set; }
        public ItemPackage ItemPackage { get; set; }

        public string ItemParentId { get; set; }
        public ItemParent ItemParent { get; set; }

        public Order Order { get; set; }
        public string OrderId { get; set; }

        public Restaurant Restaurant { get; set; }
        public string RestaurantId { get; set; }

        public ItemStatus ItemStatus { get; set; }

        public int Quantity { get; set; }

    }

    public enum ItemType
    {
        AtSale,
        BeforeSale

    }

    public enum ItemGroup
    {
        Single,
        Package,
        Parent,
        Recipe,
        Component,
        Sundry
    }
}
