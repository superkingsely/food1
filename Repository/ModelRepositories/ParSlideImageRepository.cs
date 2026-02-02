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
    internal class ParentSlideImageRepository : RepositoryBase<ParentSlideImage>, IParentSlideImageRepository
    {
        public ParentSlideImageRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<ParentSlideImage>> AddImages(List<ParentSlideImage> ParentSlideImage)
        {
            var isAddedSuccessfully = await AddRangeAsync(ParentSlideImage);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ParentSlideImage>()
                {
                    //Data = await FindByCondition(c => c.Id == ParentSlideImage.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<ParentSlideImage>()
                {
                    Message = "Failed to add tokens",
                    Status = ResponseStatus.Failed
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemoveParentSlideImages(List<ParentSlideImage> sources)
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
