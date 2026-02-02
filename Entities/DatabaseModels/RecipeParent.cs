using Entities.DatabaseModels;

namespace Entities.DatabaseModels
{
    public class RecipeParent: DbEntity
    {
        public string Name { get; set; }
        public decimal MaxQty { get; set; } = 1;
        public string ItemParentId { get; set; }
        public ItemParent ItemParent { get; set; }
        public string ItemId { get; set; }
        public Item Item { get; set; }
        public int Unit { get; set; }
        public decimal Quantity { get; set; } 
        //public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
    }
}