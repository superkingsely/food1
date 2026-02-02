using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ChargeType : DbEntity
    {
        [Required]
        public string Name { get; set; }
        public decimal AmountToDeduct { get; set; }
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
    }
}
