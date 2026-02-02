using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemTransformation : DbEntity
    {
        //[Required]
        public string ItemStoreId { get; set; }
        public ItemStoreLocation ItemStore { get; set; }

        public string ItemId { get; set; }
        public Item Item { get; set; }

        [Required]
        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        [Required]
        public string TransformationId { get; set; }
        public Transformation Transformation { get; set; }

        //Cost Of Each Transformation Ingredient Per Unit
        public double CostPer { get; set; }

        //Quantity to be Consumed Per Unit
        public double Quantity { get; set; }
        public double Waste { get; set; }
    }
}
