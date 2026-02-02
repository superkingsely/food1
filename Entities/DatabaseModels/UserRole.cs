using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DatabaseModels
{
    public class UserRole : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant  Restaurant  { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Alias { get; set; }
    }
}