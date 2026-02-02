namespace Entities.DatabaseModels
{
    public class PromoItem : DbEntity
    {
        public string ItemId { get; set; }
        public Item Item { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set;}
        public string PromotionId { get; set; }
        public Promotion Promotion { get; set; }
    }

}