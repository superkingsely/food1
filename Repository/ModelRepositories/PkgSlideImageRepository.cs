using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    internal class PackageSlideImageRepository : RepositoryBase<PackageSlideImage>, IPackageSlideImageRepository
    {
        public PackageSlideImageRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<PackageSlideImage>> AddImages(List<PackageSlideImage> PackageSlideImage)
        {
            var isAddedSuccessfully = await AddRangeAsync(PackageSlideImage);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<PackageSlideImage>()
                {
                    //Data = await FindByCondition(c => c.Id == PackageSlideImage.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<PackageSlideImage>()
                {
                    Message = "Failed to add tokens",
                    Status = ResponseStatus.Failed
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemovePackageSlideImages(List<PackageSlideImage> sources)
        {
            if (!await DeleteRange(sources))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete"
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Message = "success",
                    Data = true
                };
            }


        }

       
    }
}
