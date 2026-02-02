using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class DbEntity
    {
        [Required]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public bool IsActive { get; set; } = true;

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public DateTime LastModifiedDate { get; set; } = DateTime.UtcNow;
    }
}
