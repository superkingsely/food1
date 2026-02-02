using System;
using System.Collections.Generic;


namespace Entities.DatabaseModels
{
    public class FeatureItems : DbEntity
    {
        public Item Item { get; set;}
        public string ItemId { get; set;}
        public string Description { get; set;}

        public ItemClass ItemClass { get; set; }
        public string ItemClassId { get; set;}
    }    
}
