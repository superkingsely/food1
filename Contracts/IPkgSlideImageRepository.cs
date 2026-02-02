using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IPackageSlideImageRepository
    {
        Task<ServiceResponseModel<PackageSlideImage>> AddImages(List<PackageSlideImage> PackageSlideImage);
        Task<ServiceResponseModel<bool>> RemovePackageSlideImages(List<PackageSlideImage> sources);
        
    }
}
