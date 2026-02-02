using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Policy;

namespace Entities.DatabaseModels
{
    public class ShiftReport: DbEntity
    {
        public double Purchase { get; set; }
        public double Received { get; set; }
        public double TransferIn { get; set; }
        public double TransferOut { get; set; }
        public double Waste { get; set; }
        public double QuantitySold { get; set; }
        public string Reason { get; set; }
        public string StaffId { get; set; }
        public Staff Staff { get; set; }
        public string ApprovedById { get; set; }
        public Staff ApprovedBy { get; set; }
        public string RejectedById { get; set; }
        public Staff RejectedBy { get; set; }
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string StoreLocationId { get; set; }
        public StoreLocation StoreLocation { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }
        public string ItemId { get; set; }
        public Item Item { get; set; }
        public double OpeningQuantity { get; set;}
        public double ClosingExpected { get; set;}
        public double ClosingActual { get; set;}
        public double Variance { get; set;}
        public string Status { get; set; }
        public DateTime? ShiftStart { get; set;  }
        public DateTime? ShiftEnd { get; set; } 
        public ShiftReport()
        {
        }
        public enum ShiftStatus
        {
            Draft, Pending, Approved, Rejected
        }
    }
}