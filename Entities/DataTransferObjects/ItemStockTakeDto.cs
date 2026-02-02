using System.ComponentModel.DataAnnotations;
using System;

namespace Entities.DataTransferObjects
{
    public class CreateItemStockTakeDto
    {
        [Required]
        public string ItemStoreId { get; set; }
        [Required]
        public string UnitOfMeasurementId { get; set; }
        public double QuantityOnHand { get; set; }
        public double StockTakeQuantity { get; set; }
        public double Variance { get; set; }
        //public string Reason { get; set; }
    }

    public class GetItemStockTakeDto
    {
        public string Id { get; set; }
        public string ItemStoreId { get; set; }
        public string ItemStore { get; set; }
        public string Item { get; set; }

        public string StockTakeId { get; set; }


        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasurement { get; set; }

        public double QuantityOnHand { get; set; }
        public double StockTakeQuantity { get; set; }
        public double Variance { get; set; }
       // public string Reason { get; set; }
    }

    public class UpdateItemStockTakeDto
    {
        [Required]
        public string ItemStoreId { get; set; }
        [Required]
        public string UnitOfMeasurementId { get; set; }
        public double QuantityOnHand { get; set; }
        public double StockTakeQuantity { get; set; }
        public double Variance { get; set; }
        //public string Reason { get; set; }
    }
}
