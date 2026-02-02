using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddLoyaltyDto
    {   
        public string Name { get; set; }
        public string RestaurantId { get; set; }
        public string CustomerId { get; set; }
        public decimal Points { get; set; }
        public int Limit { get; set; }
        public bool HasLimit { get; set; }
        public decimal MinSpend { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public DateTime ExpiryDate { get; set; }

    }

    public class GetLoyaltyDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set;}
        public string CustomerId { get; set; }
        public string Customer { get; set; }
        public decimal Points { get; set; }
        public int Limit { get; set; }
        public bool HasLimit { get; set; }
        public decimal MinSpend { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public class UpdateLoyaltyDto
    {
        public string Name { get; set; }
        public int Limit { get; set; }
        public bool HasLimit { get; set; }
        public decimal MinSpend { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public DateTime ExpiryDate { get; set; }
       
    }

}
