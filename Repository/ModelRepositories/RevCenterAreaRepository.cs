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
    internal class RevCenterAreaRepository : RepositoryBase<RevCenterArea>, IRevCenterAreaRepository
    {
        public RevCenterAreaRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<RevCenterArea>> AddToItem(RevCenterArea item, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(item);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<RevCenterArea>()
                {
                    // Data = await ListAll(trackChanges)
                    // .FirstOrDefaultAsync(c => c.Id == item.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<RevCenterArea>()
                {
                    Message = "Failed to create ",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<RevCenterArea>> GetRevCenterArea(string revCenterAreaId, bool trackChanges)
        {
            //var RevCenterArea = await FindByCondition(c => c.Id == RevCenterAreaId, trackChanges);
            var revCenterArea = await ListAll(trackChanges)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == revCenterAreaId);

            if (revCenterArea is null)
            {
                return new ServiceResponseModel<RevCenterArea>()
                {
                    Message = "RevCenterArea not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<RevCenterArea>()
                {
                    Data = revCenterArea,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveRevCenterArea(RevCenterArea source)
        {
            if (!await Delete(source))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Preparation Areas"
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


        public async Task<ServiceResponseModel<bool>> RemoveRevCenterAreas(List<RevCenterArea> sources)
        {
            if (!await DeleteRange(sources))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Preparation Areas"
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
