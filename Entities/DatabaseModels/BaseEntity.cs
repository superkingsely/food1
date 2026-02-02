using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class BaseEntity : DbEntity
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }
    }
}
