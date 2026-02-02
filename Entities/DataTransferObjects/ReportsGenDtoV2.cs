using Entities.DatabaseModels;
using Entities.NonDbModels;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Entities.DataTransferObjects
{
    public class ToReturnFoodCostDto
    {
        public List<ReportFoodCostDto> Item { get; set; }
        
        public FoodCostDto Total { get; set; }
    }

    public class ReportFoodCostDto
    {
        public string Item { get; set; }
        // public DateTime DateCreated { get; set;}
        public string StoreLocation { get; set; }
        public List<FoodCostDto> Items { get; set; }
        public FoodCostDto ReportTotal { get; set; }
        //public FoodCostDto RevTotal { get; set; }
    }

    public class ToReturnResFoodCostDto
    {
        public List<ResReportFoodCostDto> Item { get; set; }
        
        //public ResFoodCostDto Total { get; set; }
    }

    public class ResReportFoodCostDto
    {
        public string Item { get; set; }
        // public DateTime DateCreated { get; set;}
        public string StoreLocation { get; set; }
        //public List<FoodCostDto> Items { get; set; }
        public ResFoodCostDto ReportTotal { get; set; }
        public ResFoodCostDto RevTotal { get; set; }
    }

    public class ToReturnWasteDto
    {
        public List<RepWasteReportDto> Item { get; set; }
        
        //public ResFoodCostDto Total { get; set; }
    }

    public class RepWasteReportDto
    {
        public string Item { get; set; }
        // public DateTime DateCreated { get; set;}
        public string StoreLocation { get; set; }
        public List<WasteReportDto> Items { get; set; }
        public WasteReportDto ReportTotal { get; set; }
    }

    public class WasteReportDto
    {
        public string Item { get; set; }
        public string UOM { get; set; }
        public double Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalAmount { get; set; }
        public string ShiftMember {get; set;}
        public string ShiftManager { get; set; }
        public decimal WastePercentage { get; set; }
      
    }
}