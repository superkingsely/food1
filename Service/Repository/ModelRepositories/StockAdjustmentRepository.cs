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
    public class StockAdjustmentRepository : RepositoryBase<StockAdjustment>, IStockAdjustmentRepository
    {
        public StockAdjustmentRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<StockAdjustment>> AddStockAdjustment(StockAdjustment stockAdjustment, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(stockAdjustment);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<StockAdjustment>()
                {
                    Data = await FindByCondition(c => c.Id == stockAdjustment.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<StockAdjustment>()
                {
                    Message = "Failed to create stock Adjustment",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<StockAdjustment> ListAllStockAdjustment (bool trackChanges)
        {
            return ListAll(trackChanges);
               
        }

        public async Task<ServiceResponseModel<List<StockAdjustment>>> GetAllStockAdjustments(bool trackChanges)
        {
            var StockAdjustments = await ListAll(trackChanges)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(StockAdjustments.Count <= 0)
            {
                return new ServiceResponseModel<List<StockAdjustment>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockAdjustment>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockAdjustment>>()
                {
                    Message = "success",
                    Data = StockAdjustments,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<StockAdjustment>>> GetAllStockAdjustmentsByRestaurant(DateFilter model, string restaurantId, bool trackChanges)
        {
            var StockAdjustment = await ListAll(trackChanges)
               
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (StockAdjustment.Count <= 0)
            {
                return new ServiceResponseModel<List<StockAdjustment>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockAdjustment>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockAdjustment>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = StockAdjustment
                };
            }
        }

        public async Task<ServiceResponseModel<StockAdjustment>> GetStockAdjustment(string StockAdjustmentId, bool trackChanges)
        {
             var StockAdjustment = await ListAll(trackChanges)
               
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == StockAdjustmentId);

            if(StockAdjustment is null)
            {
                return new ServiceResponseModel<StockAdjustment>()
                {
                    Message = "stock request not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<StockAdjustment>()
                {
                    Data = StockAdjustment,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveStockAdjustment(StockAdjustment StockAdjustment)
        {
            if(!await Delete(StockAdjustment))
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

        public async Task<ServiceResponseModel<StockAdjustment>> UpdateStockAdjustment(StockAdjustment StockAdjustment, bool trackChanges)
        {
            await Update(StockAdjustment);
            return await GetStockAdjustment(StockAdjustment.Id, trackChanges);
        }
    }
}
