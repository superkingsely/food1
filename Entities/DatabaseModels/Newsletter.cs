namespace Entities.DatabaseModels 
{
    public class Newsletter : DbEntity
    {
        public Restaurant Restaurant { get; set; }
        public string RestaurantId { get; set; }
        public List<EmailList> Emails { get; set; }

    }

    public class EmailList : DbEntity
    {
        public string Email { get; set; }
        public Newsletter Newsletter { get; set; }
        public string NewsletterId { get; set; }

    }
    
}