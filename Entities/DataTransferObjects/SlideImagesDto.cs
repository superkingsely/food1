using System;
using Entities.NonDbModels;

namespace Entities.DataTransferObjects
{
    public class AddSlideImageDto
    {
        public string ImageUrl { get; set; }
    }

    public class GetSlideImageDto
    {
        public string ImageUrl { get; set; }
    }

    public class GetPkgSlideImageDto
    {
        public string ImageUrl { get; set; }
        
    }
    public class GetParSlideImageDto
    {
        public string ImageUrl { get; set; }
    }

}