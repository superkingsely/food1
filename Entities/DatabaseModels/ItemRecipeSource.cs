using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemRecipeSource : DbEntity
    {
        
        public Source Source {get; set;}
        [Required]
        public string SourceId {get; set;}

        public ItemRecipe ItemRecipe {get; set;}
        [Required]
        public string ItemRecipeId {get; set;} 
    }
}