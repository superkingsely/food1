

using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{

    public class GetFoodCostDto
    {
        public string Id { get; set; }
        public double TransferIn { get; set; }
        public double TransferOut { get; set; }
        public double Waste { get; set; }
        public double QuantitySold { get; set; }
        public string RestaurantId { get; set; }
        public string StoreLocationId { get; set; }
        public string StoreLocation { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasurement { get; set; }
        public string ItemId { get; set; }
        public string Item { get; set; }
        public string Restaurant { get; set; }
        public double PricePerUnit { get; set; }
        public double PricePerItem { get; set; }
        public double TotalAmountSold { get; set; }
        public decimal CostItem {get; set;}
        public decimal FoodCostPercentage { get; set; }
        public double OpeningQuantity { get; set;}
        public double ClosingExpected { get; set;}
        //public DateTime DateCreated { get; set; }
    }

    public class FoodCostDto
    {
        public string Id { get; set; }
        // public double Purchase { get; set; }
        public double ReceiptQuantity { get; set; }
        public double TransferIn { get; set; }
        public double TransferOut { get; set; }
        public double Waste { get; set; }
        public double QuantitySold { get; set; }
        //public string Activity { get; set; }
        //public string Reason { get; set; }
       //public string Restaurant { get; set; }
        public string StoreLocationId { get; set; }
        public string StoreLocation { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasurement { get; set; }
        public string ItemId { get; set; }
        public string Item { get; set; }
        public double PricePerUnit { get; set; }
        public double PricePerItem { get; set; }
        public decimal TotalAmountSold { get; set; }
        public decimal CostItem {get; set;}
        public double ActualCost { get; set; }
        public decimal FoodCostPercentage { get; set; }
        public double OpeningQuantity { get; set;}
        public double ActualOpening { get; set;}
        public double ClosingExpected { get; set;}
        public double ClosingQuantity { get; set; }
        public double ClosingActual { get; set;}
        public double Variance { get; set;}
        public DateTime DateCreated { get; set; }
    }

    public class ResFoodCostDto
    {
        public double Receipts { get; set; }
        public double Transfers { get; set; }
        public double TransferOut { get; set; }
        public decimal NetSales { get; set; }
        public string StoreLocation { get; set; }
        public double WasteCost { get; set; }
        public decimal CostItem {get; set;}
        public double ActualCost { get; set; }
        public decimal FoodCostPercentage { get; set; }
        public double Opening { get; set;}
        public double QuantitySold { get; set; }
        public double Closing { get; set;}
        public decimal TheoreticalCost {get; set;}
        //public double VarianceCost { get; set;}
    }

    public class FinalCostDto
    {
        public string Restaurant { get; set; }
        public string StoreLocation { get; set; }
        public List<FoodCostDto> FoodCosts { get; set; }
        public DateTime? ShiftStart { get; set;  }
        public DateTime? ShiftEnd { get; set; } 
        public DateTime DateCreated { get; set; }
    }

    public class UpdateFoodCostDto
    {
        public string Id { get; set; }
        public double Waste { get; set; }
        public double ClosingActual { get; set; }
        public double Variance { get; set;}

    }
}