using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemPackageSource : DbEntity
    {
        
        public Source Source {get; set;}
        [Required]
        public string SourceId {get; set;}

        public ItemPackage ItemPackage {get; set;}
        [Required]
        public string ItemPackageId {get; set;} 
    }

    public class ItemParentSource : DbEntity
    {
        
        public Source Source {get; set;}
        [Required]
        public string SourceId {get; set;}

        public ItemParent ItemParent{get; set;}
        [Required]
        public string ItemParentId {get; set;} 
    }

    public class ItemClassSource : DbEntity
    {
        public Source Source {get; set;}
        [Required]
        public string SourceId {get; set;}

        public ItemClass ItemClass{get; set;}
        [Required]
        public string ItemClassId {get; set;} 
    }
}