using System;
using System.Collections.Generic;


namespace Entities.DatabaseModels
{
    public class RevCenterArea : DbEntity
    {
        public ItemPreparationArea ItemPreparationArea { get; set; }
        public string ItemPreparationAreaId { get; set; }
       
        public Item Item { get; set; }
        public string ItemId { get; set; }
        public string PrinterIp { get; set;}
       
    }

    public class PackageArea : DbEntity
    {
        public ItemPreparationArea ItemPreparationArea { get; set; }
        public string ItemPreparationAreaId { get; set; }
       
        public ItemPackage ItemPackage { get; set; }
        public string ItemPackageId { get; set; }

       
    }

    public class ParentArea : DbEntity
    {
        public ItemPreparationArea ItemPreparationArea { get; set; }
        public string ItemPreparationAreaId { get; set; }
       
        public ItemParent ItemParent { get; set; }
        public string ItemParentId { get; set; }

       
    }

    public class RecipeArea : DbEntity
    {
        public ItemPreparationArea ItemPreparationArea { get; set; }
        public string ItemPreparationAreaId { get; set; }
       
        public ItemRecipe ItemRecipe { get; set; }
        public string ItemRecipeId { get; set; }

       
    }
    
}
