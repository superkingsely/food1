using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemRecipeComponent : DbEntity
    {
        public ItemRecipeComponentBody ItemBody { get; set; }
    }

    public class ItemRecipeComponentBody : DbEntity
    {
        [Required]
        public string ItemId { get; set; }
        public Item Item { get; set; }

        [Required]
        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        public double Quantity { get; set; }
        public int Unit { get; set; }

        public ItemRecipeComponentBody(string itemId, string unitOfMeasurementId, double quantity, int unit)
        {
            ItemId = itemId;
            UnitOfMeasurementId = unitOfMeasurementId;
            Quantity = quantity;
            Unit = unit;
        }

        public ItemRecipeComponentBody()
        {
        }
    }
}
