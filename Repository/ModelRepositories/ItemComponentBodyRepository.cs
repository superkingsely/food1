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
    internal class ItemComponentBodyRepository : RepositoryBase<ItemComponentBody>, IItemComponentBodyRepository
    {
        public ItemComponentBodyRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<ItemComponentBody>> GetItemComponentBody(string itemComponentBodyId, bool trackChanges)
        {

             var itemComponentBody = await ListAll(trackChanges)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == itemComponentBodyId);

            if(itemComponentBody is null)
            {
                return new ServiceResponseModel<ItemComponentBody>()
                {
                    Message = "Item component body not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemComponentBody>()
                {
                    Data = itemComponentBody,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<ItemComponentBody>> UpdateItemComponentBody(ItemComponentBody newItemComponentBody, bool trackChanges)
        {
            await Update(newItemComponentBody);
            return await GetItemComponentBody(newItemComponentBody.Id,trackChanges);
        }

        public IQueryable<ItemComponentBody> ListItems(bool trackChanges)
        {
            return ListAll(trackChanges)
            .Include(c => c.Item)
            .Include(c => c.UnitOfMeasurement);
        }

        public async Task<ServiceResponseModel<ItemComponentBody>> Updatecomps(List<ItemComponentBody> newItem, bool trackChanges)
        {
            var isAddedSuccessfully = await UpdateRange(newItem);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemComponentBody>()
                {
                
                    Status = ResponseStatus.Success,
                    Message = " Updated Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemComponentBody>()
                {
                    Message = "Failed to update",
                    Status = ResponseStatus.Failed
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemoveItemComponentBodys(List<ItemComponentBody> components)
        {
            if (!await DeleteRange(components))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Components"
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
