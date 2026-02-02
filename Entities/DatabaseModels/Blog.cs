namespace Entities.DatabaseModels 
{
    public class Blog : DbEntity
    {
        public Restaurant Restaurant { get; set; }
        public string RestaurantId { get; set; }
        public string Headline { get; set;}
        public string Story { get; set; }

    }
    
}