using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class PriceList : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string Name { get; set; }
        public string Currency { get; set; }
        public decimal Percentage { get; set; }
        public bool Selectable { get; set; }

       
    }
}
