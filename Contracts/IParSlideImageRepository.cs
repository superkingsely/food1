using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IParentSlideImageRepository
    {
        Task<ServiceResponseModel<ParentSlideImage>> AddImages(List<ParentSlideImage> ParentSlideImage);
        Task<ServiceResponseModel<bool>> RemoveParentSlideImages(List<ParentSlideImage> sources);
        
    }
}
