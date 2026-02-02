using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    internal class ItemLogRepository : RepositoryBase<ItemLog>, IItemLogRepository
    {
        public ItemLogRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<ItemLog>> AddItemLog(ItemLog ItemLog, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(ItemLog);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemLog>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == ItemLog.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemLog>()
                {
                    Message = "Failed to create ItemLog",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemLog>>> GetAllItemLogs(bool trackChanges)
        {
            var ItemLog = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (ItemLog.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemLog>>()
                {
                    Message = "No content",
                    Data = new List<ItemLog>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemLog>>()
                {
                    Status = ResponseStatus.Success,
                    Data = ItemLog,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemLog>>> GetAllItemLogsByRestaurant(DateFilter model, string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var itemLog = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated && model.DateTo.Value >= c.DateCreated)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.Staff)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemLog.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemLog>>()
                {
                    Message = "No content",
                    Data = new List<ItemLog>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemLog>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemLog,
                    Message = "success"
                };
            }
        }
        
        public async Task<ServiceResponseModel<List<ItemLog>>> GetLogsByItem(DateFilter model, string itemId, string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var itemLog = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.Item.Id == itemId)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated && model.DateTo.Value >= c.DateCreated)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.Staff)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemLog.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemLog>>()
                {
                    Message = "No content",
                    Data = new List<ItemLog>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemLog>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemLog,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<ItemLog>> GetItemLog(string ItemLogId, bool trackChanges)
        {
            var itemLog = await ListAll(trackChanges)
               .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.Staff)
               .OrderByDescending(c => c.DateCreated)
               .FirstOrDefaultAsync(c => c.Id == ItemLogId);

            if (itemLog is null)
            {
                return new ServiceResponseModel<ItemLog>()
                {
                    Message = "Item Log not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemLog>()
                {
                    Data = itemLog,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<ItemLog>> UpdateItemLog(ItemLog newItemLog, bool trackChanges)
        {
            await Update(newItemLog);
            return await GetItemLog(newItemLog.Id, trackChanges);
        }
    }
}
