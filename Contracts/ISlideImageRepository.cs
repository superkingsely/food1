using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface ISlideImageRepository
    {
        Task<ServiceResponseModel<SlideImage>> AddImages(List<SlideImage> SlideImage);
        Task<ServiceResponseModel<bool>> RemoveSlideImages(List<SlideImage> sources);
        
    }
}
