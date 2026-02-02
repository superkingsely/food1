using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DatabaseModels
{
    public class CustomRole : BaseEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        // [Required]
        // public string Name { get; set; }

    }
}