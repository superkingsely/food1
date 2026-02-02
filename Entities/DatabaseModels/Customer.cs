using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.DatabaseModels
{
    public class Customer : DbEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        [Required]
        public string Email { get; set; }
        public string UserId { get; set; }
        public BaseUser User { get; set; }
        public string PhoneNumber { get; set; }
        public string UserName { get; set; }
        [Required]
        public Restaurant Restaurant { get; set; }
        public string RestaurantId { get; set; }
        public string SourceId { get; set; }
        public Source Source { get; set; }
        public Loyalty Loyalty { get; set; }
        public string LoyaltyId { get; set; }

    }
}

