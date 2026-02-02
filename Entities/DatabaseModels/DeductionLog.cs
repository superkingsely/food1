using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Policy;

namespace Entities.DatabaseModels
{
    public class DeductionLog : DbEntity
    {

        [Required]
        public string Activity { get; set; }
        public string Reason { get; set; }
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public string StoreLocationId { get; set; }
        public StoreLocation StoreLocation { get; set; }

        public string OriginLocationId { get; set; }
        public StoreLocation OriginLocation { get; set; }

        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        public string ItemId { get; set; }
        public Item Item { get; set; }

        public double QuantityDeducted { get; set;}
        public double QuantityAdded { get; set;}
        public double OpeningQuantity { get; set;}
        public double ClosingQuantity { get; set;}
        public DeductionLog()
        {
        }
    }
}