using System;

namespace Entities.DatabaseModels
{
    public class StockMovementLog : DbEntity
    {
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string ItemId { get; set; }
        public Item Item { get; set; }

        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        public string StoreLocationId { get; set; }
        public StoreLocation StoreLocation { get; set; }

        public string OrderId { get; set; }
        public Order Order { get; set; }

        public double Quantity { get; set; }
        public double OpeningQuantity { get; set; }

        public string Description { get; set;}

        public decimal Price { get; set; }
        public bool IsSettled { get; set; }
        // public string Status { get; set; }
        

        public StockMovement Type { get; set; }

        public StockMovementLog()
        {
        }

        // public StockMovementLog(string itemId, double quantity, StockMovement type, string unitOfMeasurementId, string description)
        // {
        //     ItemId = itemId;
        //     Quantity = quantity;
        //     Type = type;
        //     UnitOfMeasurementId = unitOfMeasurementId;
        //     Description = description;
        // }

        public StockMovementLog(string itemId, double quantity, StockMovement type, string unitOfMeasurementId, string storeLocationId, string restaurantId, string description, double openingQuantity, decimal price, string orderNo, bool isSettled)
        {
            ItemId = itemId;
            Quantity = quantity;
            Type = type;
            UnitOfMeasurementId = unitOfMeasurementId;
            StoreLocationId = storeLocationId;
            RestaurantId = restaurantId;
            Description = description;
            OpeningQuantity = openingQuantity;
            Price = price;
            OrderId = orderNo;
            IsSettled = isSettled;
        }

    }

    public enum StockMovement
    {
        Remove, Add
    }
}
