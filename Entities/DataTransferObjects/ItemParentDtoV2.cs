using System;
namespace Entities.DataTransferObjects
{
    public class AddItemParentDtoV2
    {
        public string RestaurantId { get; set; }
        public List<AddItemRevenueCenterDto> RevenueCenters { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string Name { get; set; }
        public string ItemGroup { get; set; }
        public string ItemClassId { get; set; }
        public string ToppingClassId { get; set; }
        public bool ToppingRequired { get; set; }
        public string ItemType { get; set; }
        //public string ItemPreparationAreaId { get; set; }
        //public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string ImageUrl { get; set; }
        public string SlideImage { get; set; }
        public bool InnerPrice { get; set; }
        public string Description { get; set;}
        //public string ImageAltText { get; set; }
        public List<AddParentItemDto> Items { get; set; }
        public List<AddParentRecipeDto> ParentRecipes { get; set; }
        public List<AddItemPackageSourceDto> ParentSources { get; set; }
    }

    public class SearchParentByName
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string SellingPrice { get; set; }
        public string ItemClassId { get; set; }
        public string ItemClass { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasure { get; set; }
        public string ItemGroup { get; set; }
        public bool IsActive {get; set;}
       
    }
}