using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemSource : DbEntity
    {
        
        public Source Source {get; set;}
        [Required]
        public string SourceId {get; set;}

        public Item Item {get; set;}
        [Required]
        public string ItemId {get; set;} 
    }
}