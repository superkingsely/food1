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
    public class ItemLocationRepository : RepositoryBase<ItemLocation>, IItemLocationRepository
    {
        public ItemLocationRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<ItemLocation>> AddItemLocation(ItemLocation order, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(order);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemLocation>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == order.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemLocation>()
                {
                    Message = "Failed to create ItemLocation",
                    Status = ResponseStatus.Failed
                };
            }
        }

      

        public async Task<ServiceResponseModel<ItemLocation>> GetItemLocation(string itemLocationId, bool trackChanges)
        {
            //var item = await FindByCondition(c => c.Id == itemId, trackChanges);
            var item = await ListAll(trackChanges)
                 .Include(c => c.StoreLocation)
                 .Include(c => c.Item)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == itemLocationId);


            if (item is null)
            {
                return new ServiceResponseModel<ItemLocation>()
                {
                    Message = "Item not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemLocation>()
                {
                    Data = item,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemLocation>>> GetAllItemLocations(bool trackChanges)
        {
            var ItemLocations = await ListAll(trackChanges)
               .Include(c => c.StoreLocation)
                 .Include(c => c.Item)
               
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (ItemLocations.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemLocation>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemLocation>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemLocation>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = ItemLocations
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemLocation(ItemLocation ItemLocation)
        {
            if (!await Delete(ItemLocation))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete"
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

        public async Task<ServiceResponseModel<bool>> RemoveItemLocations(List<ItemLocation> sources)
        {
            if (!await DeleteRange(sources))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Locations"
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

        public async Task<ServiceResponseModel<ItemLocation>> UpdateItemLocation(ItemLocation newItemLocation, bool trackChanges)
        {
            await Update(newItemLocation);
            return await GetItemLocation(newItemLocation.Id, trackChanges);
        }



        public IQueryable<ItemLocation> GetLocations(bool trackChanges)
        {
            return ListAll(trackChanges)
                .Include(c => c.StoreLocation)
                 .Include(c => c.Item)
                 .Where(c => c.IsActive == true);

        }
    }
}
