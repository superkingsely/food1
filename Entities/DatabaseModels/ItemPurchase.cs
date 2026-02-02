namespace Entities.DatabaseModels
{
    public class ItemPurchase : DbEntity
    {
        public int Quantity { get; set; }

        public decimal PriceSold { get; set; }

    }
}
