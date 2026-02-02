using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemStoreLocation : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        [Required]
        public string StoreLocationId { get; set; }
        public StoreLocation StoreLocation { get; set; }

        [Required]
        public string ItemId { get; set; }
        public Item Item { get; set; }

        [Required]
        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }
        public string UnitOfMeasurementRelationshipId { get; set; }
        public UnitOfMeasurementRelationship UnitOfMeasurementRelationship { get; set; }

        public double AvailableQuantity { get; set; }

        public double ThresholdQuantity { get; set; } = 0;

        public ItemStoreReorder Reorder { get; set; }

        public ItemStoreLocation(string restaurantId, string itemId,  double availableQuantity, string unitOfMeasurementId, string storeLocationId, double thresholdQuantity = 5)
        {
            RestaurantId = restaurantId;
            StoreLocationId = storeLocationId;
            ItemId = itemId;
            UnitOfMeasurementId = unitOfMeasurementId;
            AvailableQuantity = availableQuantity;
            ThresholdQuantity = thresholdQuantity;
        }

        public ItemStoreLocation()
        {
        }

       
    }
}
