using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Policy;

namespace Entities.DatabaseModels
{
    public class FinalShift: DbEntity
    {
        public Restaurant Restaurant { get; set;}
        public string RestaurantId { get; set; }
        public StoreLocation StoreLocation { get; set; }
        public string StoreLocationId { get; set; }
        public string StaffId { get; set; }
        public Staff Staff { get; set; }
        public string ApprovedById { get; set; }
        public Staff ApprovedBy { get; set; }
        public string RejectedById { get; set; }
        public Staff RejectedBy { get; set; }
        public DateTime? ShiftStart { get; set;  }
        public DateTime? ShiftEnd { get; set; }
        public DateTime? DateApproved { get; set; } 
        public string Status { get; set; }

        public List<ShiftReport> ShiftReports { get; set; }

        public FinalShift()
        {

        }
        
    }
}