using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemComponent : DbEntity
    {
        public ItemComponentBody ItemBody { get; set; }
    }

    public class ItemComponentBody : DbEntity
    {
        [Required]
        public string ItemId { get; set; }
        public Item Item { get; set; }

        [Required]
        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        public double Quantity { get; set; }
        public decimal Unit { get; set; }
        public decimal Cost { get; set; }

        public ItemComponentBody(string itemId, string unitOfMeasurementId, double quantity, int unit)
        {
            ItemId = itemId;
            UnitOfMeasurementId = unitOfMeasurementId;
            Quantity = quantity;
            Unit = unit;
        }

        public ItemComponentBody()
        {
            
        }
    }
}
