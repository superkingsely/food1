
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddPriceListDto
    {
        public string Name { get; set; }
        //public string Description { get; set; }
        public string RestaurantId { get; set; }
        public string Currency { get; set; }
        public bool Selectable { get; set; }
        public decimal Percentage { get; set; }
        //public List<AddPriceListItemDto> Items { get; set; }

    }

    public class GetPriceListDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string Currency { get; set; }
        public bool Selectable { get; set; }
        public decimal Percentage { get; set; }
        //public List<GetPriceListItemDto> PriceListItems { get; set; }
        public bool IsActive { get; set; } 
        public DateTime DateCreated { get; set; }
    }

    public class GetPriceListItemDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ItemClassId { get; set; }
         public string ItemGroup { get; set; }
        public decimal SellingPrice { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public List<GetItemRevenueCenterDto> RevenueCenters { get; set; }
        public decimal CostPrice { get; set; }
        public string ItemClass { get; set; }
        public string ToppingClassId { get; set; }
        public string ToppingClass { get; set; }
        public List<GetRevCenterAreaDto> PreparationAreas { get; set; }
        public List<GetRecipeParentDto> RecipeParents { get; set; }
        public List<GetItemSourceDto> Sources { get; set; }
        public string ImageUrl { get; set; }
        public string TaxId {get; set;}
        public int Unit { get; set; } 
        public string UnitOfMeasure { get; set; }
        //public int MaxQty { get; set; }
        public decimal BaseUnit { get; set; }
        public decimal Limit { get; set; }
        public bool HasRecipeParents { get; set; } 
        public bool IsVariablePrice { get; set; }

    }

    public class UpdatePriceListDto
    {
        public string Name { get; set; }
        //public string RestaurantId { get; set; }
        public string Currency { get; set; }
        public decimal Percentage { get; set; }
        public bool Selectable { get; set; }
       
    }

}
