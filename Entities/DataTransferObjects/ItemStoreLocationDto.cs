using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
    public class UpdateItemStoreLocationDto
    {
        //public double StockTakeQuantity { get; set; }
        public double ThresholdQuantity { get; set; }
    }

    public class GetItemStoreLocationDto
    {
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string Item { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasurement { get; set; }
        public double AvailableQuantity { get; set; }
        public double ThresholdQuantity { get; set; }
        public DateTime DateModified { get; set; }
    }
    
    public class GetItemStockDto
    {
        public string Id { get; set; }

        public string StoreLocationId { get; set; }
        public string StoreLocation { get; set; }

        public string ItemId { get; set; }
        public string Item { get; set; }

        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasurement { get; set; }

        public double AvailableQuantity { get; set; }
        public double ThresholdQuantity { get; set; }

        public DateTime DateCreated { get; set; } 
        public DateTime? DateModified { get; set; }

    }
}


