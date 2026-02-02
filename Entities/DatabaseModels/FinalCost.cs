using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Policy;

namespace Entities.DatabaseModels
{
    public class FinalCost: DbEntity
    {
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string StoreLocationId { get; set; }
        public StoreLocation StoreLocation { get; set; }
        public string Status { get; set; }
        public List<FoodCostReport> FoodCosts { get; set; }
        public DateTime? ShiftStart { get; set;  }
        public DateTime? ShiftEnd { get; set; } 
        public FinalCost()
        {
        }
        public enum ShiftStatus
        {
            Open, Closed 
        }
    }
}