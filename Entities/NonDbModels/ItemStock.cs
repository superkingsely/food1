using System;
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.NonDbModels
{
    public class ItemStock : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        [Required]
        public string ItemId { get; set; }
        public Item Item { get; set; }

        [Required]
        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        public double AvailableQuantity { get; set; }
        public double ThresholdQuantity { get; set; } = 5;

        public ItemStock(string restaurantId, string itemId, double availableQuantity, string unitOfMeasurementId, double thresholdQuantity = 5)
        {
            RestaurantId = restaurantId;
            ItemId = itemId;
            AvailableQuantity = availableQuantity;
            UnitOfMeasurementId = unitOfMeasurementId;
            ThresholdQuantity = thresholdQuantity;
        }

        public ItemStock()
        {
        }
    }
}
