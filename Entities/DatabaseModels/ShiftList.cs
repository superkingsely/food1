namespace Entities.DatabaseModels 
{
    public class ShiftList : DbEntity
    {
        public Restaurant Restaurant { get; set; }
        public string RestaurantId { get; set; }
        public string Name { get; set; }
        public List<ShiftItem> Items { get; set; }
    }

    public class ShiftItem : DbEntity 
    {
        public string ItemId { get; set; }
        public Item Item { get; set; }
    }

}