using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class Loyalty : DbEntity
    {
        //public string Name { get; set; }
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string CustomerId { get; set; }
        public Customer Customer { get; set; }
        public decimal Points { get; set; }
        public int Limit { get; set; }
        public bool HasLimit { get; set; }
        public decimal MinSpend { get; set; }
        //public DateTime ValidFrom { get; set; }
        //public DateTime ValidTo { get; set; }
        public DateTime ExpiryDate { get; set; }

    }
}
