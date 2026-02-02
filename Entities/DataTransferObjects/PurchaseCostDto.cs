namespace Entities.DataTransferObjects
{
   public class GetPurchaseCostDto 
   {
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Tax { get; set; }

   }

   public class UpdatePurchaseCostDto
    {
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Tax { get; set; }
    }
}