using System;
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddItemPackageDtoV2
    {
        public string RestaurantId { get; set; }
        //public string RevenueCenterId { get; set; }
        public string Name { get; set; }
        public string ItemType { get; set; }
        public string ItemGroup { get; set; }
        public string ItemClassId { get; set; }
        public string ToppingClassId { get; set; }
        public bool ToppingRequired { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public decimal SellingPrice { get; set; }
        public string ImageUrl { get; set; }
        public string SlideImage { get; set; }
        public string Description { get; set;}
        public List<AddItemRevenueCenterDto> RevenueCenters { get; set; }
        public List<AddItemPackageSourceDto> PackageSources { get; set; }
        public List<AddPackageItemDto> Items { get; set; }
        public List<AddPackageParentItemDto> ParentItems { get; set; }
        public List<AddPackageRecipeItemDto> PackageRecipes { get; set; }
        //public List<string> SourceIds { get; set; }
    }

    public class PackageToRevDto
    {
        public string RestaurantId { get; set; }
        public string RevenueCenterId { get; set; }
        
    }

    public class GetItemPackageDtoV2
    {
        public string Id { get; set; }
        public GetRevenueCenterDto RevenueCenter { get; set; }
        public string Name { get; set; }
        public string ItemType { get; set; }
        public string ItemGroup { get; set; }
        public GetItemClassDto ItemClass { get; set; }
        public string ToppingClassId { get; set; }
        public bool ToppingRequired { get; set; }        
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
        public List<GetPackageRecipeItemDto> PackageRecipes { get; set; }

        public bool IsActive { get; set; }
    }

    public class GetSimplifiedItemPackageDtoV2
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string RevenueCenter { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string ItemGroup { get; set; }
       //public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ItemPreparationArea { get; set; }
        public string Description { get; set;}
        public List<GetPackageItemDto> Items { get; set; }
        public List<GetPackageParentItemDto> ParentItems { get; set; }
        //public List<GetSimpPackageRecipeItemDto> PackageRecipes { get; set; }
        public bool IsActive {get; set;}
    }

    public class GetOfficeItemPackageDtoV2
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string RevenueCenter { get; set; }
        public string ItemClass { get; set; }
        public string ItemGroup { get; set; }
       //public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ItemPreparationArea { get; set; }
    
        public bool IsActive {get; set;}
    }

    public class SearchPackageByName
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string SellingPrice { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal CostPrice { get; set; }
        public string ItemGroup { get; set; }
        public bool IsActive {get; set;}
       
    }


    public class UpdatePackageItemDtoV2
    {
        public string Name { get; set; }
        public string ItemClassId { get; set; }
        public string ToppingClassId { get; set; }
        public bool ToppingRequired { get; set; }
        //public int Unit { get; set; } = 1;
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string Description { get; set;}
        public List<AddItemPackageSourceDto> PackageSources { get; set; }
        //public bool IsActive { get; set; }
    }

}

