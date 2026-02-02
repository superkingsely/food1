

using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{

    public class GetInventoryShiftDto
    {
        public string Id { get; set; }
        public string StaffId { get; set;}
        public string Initiator { get; set;}
        public string ApprovedBy { get; set; }
        public string RejectedBy { get; set;}
        public double Purchase { get; set; }
        public double Received { get; set; }
        public double TransferIn { get; set; }
        public double TransferOut { get; set; }
        public double Waste { get; set; }
        public double QuantitySold { get; set; }
        // public string Activity { get; set; }
        // public string Reason { get; set; }
        public string Restaurant { get; set; }
        public string StoreLocation { get; set; }
        public string UnitOfMeasurement { get; set; }
        public string Item { get; set; }
        public string ItemId { get; set; }
        public double OpeningQuantity { get; set;}
        public double ClosingExpected { get; set;}
        public double ClosingActual { get; set;}
        public double Variance { get; set;}
        public DateTime ShiftStart { get; set; }
        public DateTime ShiftEnd { get; set; }
        public string Status { get; set; }
        //public DateTime DateCreated { get; set; }
    }

    public class InventoryShiftDto
    {
        public string Id { get; set;}
        public double Purchase { get; set; }
        public double Received { get; set; }
        public double TransferIn { get; set; }
        public double TransferOut { get; set; }
        public double Waste { get; set; }
        public double QuantitySold { get; set; }
        public string Activity { get; set; }
        public string Reason { get; set; }
        public string Restaurant { get; set; }
        public string StoreLocation { get; set; }
        public string UnitOfMeasurement { get; set; }
        public string UnitOfMeasuremenId { get; set; }
        public string Item { get; set; }
        public string ItemId { get; set; }
        public double OpeningQuantity { get; set;}
        public double ClosingExpected { get; set;}
        public double ClosingActual { get; set;}
        public double Variance { get; set;}
        public DateTime DateCreated { get; set; }
    }

     public class AddInventoryShiftDto
    {
        //public string StaffId { get; set;}
        public double Purchase { get; set; }
        public double Received { get; set; }
        public double TransferIn { get; set; }
        public double TransferOut { get; set; }
        public double Waste { get; set; }
        public double QuantitySold { get; set; }
        //public string Activity { get; set; }
        //public string Reason { get; set; }
        //public string Restaurant { get; set; }
        //public string StoreLocationId { get; set; }
        public string UnitOfMeasuremenId { get; set; }
        public string ItemId { get; set; }
        public double OpeningQuantity { get; set;}
        //public double ClosingExpected { get; set;}
        public double ClosingActual { get; set;}
        public double Variance { get; set;}
        //public DateTime DateCreated { get; set; }
    }

    public class FinalShiftReportDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string StaffId { get; set;}
        public string Initiator { get; set;}
        public string ApprovedBy { get; set; }
        public string RejectedBy { get; set;}
        public string StoreLocation { get; set; }
        public string Status { get; set; }
        public DateTime ShiftStart { get; set; }
        public DateTime ShiftEnd { get; set; }
        public DateTime DateApproved { get; set; }
        public DateTime DateCreated { get; set; }
        public List<InventoryShiftDto> ShiftReports { get; set; }
    
    }

    public class UpdateInventoryShiftDto
    {
        public string Id { get; set; }
        //public string UnitOfMeasurementId { get; set; }
        public double Waste { get; set; }
        public double ClosingActual { get; set; }
        public double Variance { get; set;}

    }

    public class ApproveShiftReportDto
    {
        public string ShiftReportId { get; set; }
        public string ApprovedById { get; set;}

    }

    public class RejectShiftReportDto
    {
        public string ShiftReportId { get; set; }
        public string RejectedById { get; set;}

    }

}