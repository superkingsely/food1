namespace Entities.DataTransferObjects
{
    public class AddPromotionDto 
   {   
        public string Name { get; set; }
        public List<AddPromoItemDto> PromoItems { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DayOfWeek? PromoDay { get; set; }
        public decimal Value { get; set; }
        public decimal Amount { get; set; }
        public string PromoType { get; set; }
        public string PromoUseType { get; set; }
        public string RestaurantId { get; set; }

   }
   public class GetPromotionDto 
   {
        public string Name { get; set; }
        //public List<string> ItemIds { get; set; }
        public List<GetPromoItemDto> PromoItems { get; set;}
        public DateTime? ExpiryDate { get; set; }
        public DayOfWeek? PromoDay { get; set; }
        public decimal Value { get; set; }
        public decimal Amount { get; set; }
        public string PromoType { get; set; }
        public string PromoUseType { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set;}

   }

   public class UpdatePromotionDto
    {
        //public List<string> ItemIds { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DayOfWeek? PromoDay { get; set; }
    }
}