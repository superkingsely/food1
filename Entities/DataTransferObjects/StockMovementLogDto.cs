

using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddStockMovementLogDto
    {
        public string RestaurantId { get; set; }
        public string ItemId { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string StoreLocationId { get; set; }
        public double Quantity { get; set; }
        public StockMovement Type { get; set; }
    }

    public class GetStockMovementLogDto
    {
        public string RestaurantId { get; set; }
        public string ItemId { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string StoreLocationId { get; set; }
        public double Quantity { get; set; }
        public StockMovement Type { get; set; }
    }

}