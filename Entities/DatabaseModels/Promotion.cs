namespace Entities.DatabaseModels
{
    public class Promotion : DbEntity
    {
        public string Name { get; set; }
        public List<string> ItemIds { get; set; }
        public List<PromoItem> PromoItems { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal Value { get; set; }
        public decimal Amount { get; set; }
        public string PromoType { get; set; }
        public string PromoUseType { get; set; }
        public string RestaurantId { get; set; }
        public DayOfWeek? PromoDay { get; set; }
        public Restaurant Restaurant { get; set; }
        // public string RevenueCenterId { get; set; }
        // public RevenueCenter RevenueCenter { get; set; }
        
    }

    public enum PromoType
    {
        Date,
        Time
    }

    public enum PromoUseType
    {
        Amount,
        Percent
    }

}