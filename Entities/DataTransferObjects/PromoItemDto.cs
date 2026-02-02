namespace Entities.DataTransferObjects
{
    public class AddPromoItemDto 
   {    
        public string ItemId { get; set; }

   }
   public class GetPromoItemDto 
   {
        public string ItemId { get; set; }
        public string Item { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set;}
        public string PromotionId { get; set; }

   }
}