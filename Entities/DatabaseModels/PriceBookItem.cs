using System;
using System.Collections.Generic;


namespace Entities.DatabaseModels
{
    public class PriceBookItem : DbEntity
    {
        public string PriceBookId { get; set; }
        public PriceBook PriceBook { get; set; }

        public List<ItemPrice> ItemPrices { get; set; }

        public Item Item { get; set; }
        public string ItemId { get; set; }

        public string ItemPackageId { get; set; }
        public ItemPackage ItemPackage { get; set; }

        public string ItemParentId { get; set; }
        public ItemParent ItemParent { get; set; }

        public string ItemRecipeId { get; set; }
        public ItemRecipe ItemRecipe { get; set; }

       
    }
    
}
