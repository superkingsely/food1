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
    internal class SlideImageRepository : RepositoryBase<SlideImage>, ISlideImageRepository
    {
        public SlideImageRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<SlideImage>> AddImages(List<SlideImage> slideImage)
        {
            var isAddedSuccessfully = await AddRangeAsync(slideImage);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<SlideImage>()
                {
                    //Data = await FindByCondition(c => c.Id == SlideImage.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<SlideImage>()
                {
                    Message = "Failed to add tokens",
                    Status = ResponseStatus.Failed
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemoveSlideImages(List<SlideImage> sources)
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
