using System;
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddBlogDto
    {
        public string RestaurantId { get; set; }
        public string Headline { get; set;}
        public string Story { get; set; }

    }

    public class GetBlogDto
    { 
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string Headline { get; set;}
        public string Story { get; set; }
        public DateTime DateCreated {get; set;}
        public bool IsActive { get; set; }
    }

    public class UpdateBlogDto
    {
        public string Headline { get; set;}
        public string Story { get; set; }
    }
    
}

