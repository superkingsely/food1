using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Policy;

namespace Entities.DatabaseModels
{
    public class FoodCostReport: DbEntity
    {
        public double TransferIn { get; set; }
        public double TransferOut { get; set; }
        public double Usage { get; set; }
        public double Waste { get; set; }
        public double QuantitySold { get; set; }

        public string Activity { get; set; }
        public string Reason { get; set; }
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public string StoreLocationId { get; set; }
        public StoreLocation StoreLocation { get; set; }

        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        public string ItemId { get; set; }
        public Item Item { get; set; }
        public double PricePerUnit { get; set; }
        public double PricePerItem { get; set; }
        public decimal ActualCost { get; set; }
        public decimal CostItem {get; set;}
        public decimal FoodCostPercentage { get; set; }
        public decimal TotalAmountSold { get; set; }
        public double OpeningQuantity { get; set;}
        public double ClosingExpected { get; set;}
        public double ClosingActual { get; set;}
        public double Variance { get; set; }
        public string Status { get; set; }
        public DateTime? ShiftStart { get; set;  }
        public DateTime? ShiftEnd { get; set; } 
        public FoodCostReport()
        {
        }
        public enum ShiftStatus
        {
            Open, Closed 
        }
    }
}