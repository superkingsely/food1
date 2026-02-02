using System;
using System.Collections.Generic;


namespace Entities.DatabaseModels
{
    public class BannerImages : DbEntity
    {
        public string ImageUrl { get; set;}
    }   

    public class MobileImages : DbEntity
    {
        public string ImageUrl { get; set;}
    }    

    public class SlideImage : DbEntity
    {
        public Item Item{ get; set;}
        public string ItemId { get; set; }
        public string ImageUrl { get; set;}
    }

    public class PackageSlideImage : DbEntity
    {
        public ItemPackage ItemPackage{ get; set;}
        public string ItemPackageId { get; set; }
        public string ImageUrl { get; set;}
    }

    public class ParentSlideImage : DbEntity
    {
        public ItemParent ItemParent{ get; set;}
        public string ItemParentId { get; set; }
        public string ImageUrl { get; set;}
    }
    
}
