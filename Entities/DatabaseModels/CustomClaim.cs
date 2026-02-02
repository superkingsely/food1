using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DatabaseModels
{
    public class CustomClaim : BaseEntity
    {
        // [Required]
        // public string Name { get; set; } // The actual claim name being stored in the system

        [Required]
        public string Alias { get; set; } //this is what is shown to the user when they fetch claims
    }
}