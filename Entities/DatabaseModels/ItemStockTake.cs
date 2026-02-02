using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemStockTake : DbEntity
    {
        [Required]
        public string ItemStoreId { get; set; }
        public ItemStoreLocation ItemStore { get; set; }

        [Required]
        public string StockTakeId { get; set; }
        public StockTake StockTake { get; set; }

        public string SerialNo { get; set; }
        public DateTime? ExpiryDate { get; set; }

        [Required]
        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        public double QuantityOnHand { get; set; }
        public double StockTakeQuantity { get; set; }
        public double Variance { get; set; }
        public string Reason { get; set; }

    }
}
