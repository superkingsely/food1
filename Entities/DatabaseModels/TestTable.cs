using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class Test : DbEntity
    {
        [Required]
        public string Name { get; set; }

    }
}
