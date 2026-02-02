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
    public class StockTakeRepository : RepositoryBase<StockTake>, IStockTakeRepository
    {
        public StockTakeRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<StockTake>> AddStockTake(StockTake stockTake, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(stockTake);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<StockTake>()
                {
                    Data = await FindByCondition(c => c.Id == stockTake.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<StockTake>()
                {
                    Message = "Failed to create stock request",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<StockTake> ListAllStockTake (bool trackChanges)
        {
            return ListAll(trackChanges);
               
        }

        public async Task<ServiceResponseModel<List<StockTake>>> GetAllStockTakes(bool trackChanges)
        {
            var stockTakes = await ListAll(trackChanges)
                .Include(c => c.StockAdjustment)
                .Include(c => c.StoreLocation)
                .Include(c => c.Restaurant)
                .Include(c => c.User)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStore.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStore.StoreLocation)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(stockTakes.Count <= 0)
            {
                return new ServiceResponseModel<List<StockTake>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockTake>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockTake>>()
                {
                    Message = "success",
                    Data = stockTakes,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<StockTake>>> GetAllStockTakesByRestaurant(DateFilter model, string restaurantId, bool trackChanges)
        {
            var stockTake = await ListAll(trackChanges)
                .Include(c => c.StockAdjustment)
                .Include(c => c.StoreLocation)
                .Include(c => c.Restaurant)
                .Include(c => c.User)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStore.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStore.StoreLocation)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (stockTake.Count <= 0)
            {
                return new ServiceResponseModel<List<StockTake>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockTake>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockTake>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = stockTake
                };
            }
        }

        public async Task<ServiceResponseModel<StockTake>> GetStockTake(string stockTakeId, bool trackChanges)
        {
             var stockTake = await ListAll(trackChanges)
                .Include(c => c.StockAdjustment)
                .Include(c => c.StoreLocation)
                .Include(c => c.Restaurant)
                .Include(c => c.User)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStore.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStore.StoreLocation)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == stockTakeId);

            if(stockTake is null)
            {
                return new ServiceResponseModel<StockTake>()
                {
                    Message = "stock request not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<StockTake>()
                {
                    Data = stockTake,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveStockTake(StockTake stockTake)
        {
            if(!await Delete(stockTake))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "failed to delete stock request",
                    Data = false
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Data = true,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<StockTake>> UpdateStockTake(StockTake stockTake, bool trackChanges)
        {
            await Update(stockTake);
            return await GetStockTake(stockTake.Id, trackChanges);
        }
    }
}
