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
    public class StockRequestRepository : RepositoryBase<StockRequest>, IStockRequestRepository
    {
        public StockRequestRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<StockRequest>> AddStockRequest(StockRequest stockRequest, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(stockRequest);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<StockRequest>()
                {
                    Data = await ListAll(trackChanges)
                        .Include(c => c.ApprovedBy)
                        .Include(c => c.Restaurant)
                        .Include(c => c.DeliveryLocation)
                        .Include(c => c.SenderLocation)
                        .Include(c => c.Vendor)
                        .Include(c => c.SenderRestaurant)
                        .Include(c => c.RequestedBy)
                        .Include(c => c.Items)
                        .ThenInclude(c => c.Item.ItemClass)
                    .FirstOrDefaultAsync(c => c.Id == stockRequest.Id),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<StockRequest>()
                {
                    Message = "Failed to create stock request",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<StockRequest> ListAllStockRequest (bool trackChanges)
        {
            return ListAll(trackChanges);
               
        }

        public async Task<ServiceResponseModel<List<StockRequest>>> GetAllStockRequests(bool trackChanges)
        {
            var StockRequests = await ListAll(trackChanges)
                .Include(c => c.ApprovedBy)
                .Include(c => c.Restaurant)
                .Include(c => c.DeliveryLocation)
                .Include(c => c.SenderLocation)
                .Include(c => c.Vendor)
                .Include(c => c.SenderRestaurant)
                .Include(c => c.RequestedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.RejectedBy)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(StockRequests.Count <= 0)
            {
                return new ServiceResponseModel<List<StockRequest>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockRequest>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockRequest>>()
                {
                    Message = "success",
                    Data = StockRequests,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<StockRequest>>> GetAllStockRequestsByRestaurant(DateFilter model, string restaurantId, bool trackChanges)
        {
            var stockRequest = await ListAll(trackChanges)
                .Include(c => c.ApprovedBy)
                .Include(c => c.Restaurant)
                .Include(c => c.DeliveryLocation)
                .Include(c => c.SenderLocation)
                .Include(c => c.Vendor)
                .Include(c => c.SenderRestaurant)
                .Include(c => c.RequestedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.RejectedBy)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom <= c.DateCreated && model.DateTo >= c.DateCreated)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (stockRequest.Count <= 0)
            {
                return new ServiceResponseModel<List<StockRequest>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockRequest>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockRequest>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = stockRequest
                };
            }
        }

        public async Task<ServiceResponseModel<StockRequest>> GetStockRequest(string stockRequestId, bool trackChanges)
        {
             var StockRequest = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.DeliveryLocation)
                .Include(c => c.SenderLocation)
                .Include(c => c.Vendor)
                .Include(c => c.SenderRestaurant)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.RequestedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == stockRequestId);

            if(StockRequest is null)
            {
                return new ServiceResponseModel<StockRequest>()
                {
                    Message = "stock request not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<StockRequest>()
                {
                    Data = StockRequest,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveStockRequest(StockRequest StockRequest)
        {
            if(!await Delete(StockRequest))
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

        public async Task<ServiceResponseModel<StockRequest>> UpdateStockRequest(StockRequest StockRequest, bool trackChanges)
        {
            await Update(StockRequest);
            return await GetStockRequest(StockRequest.Id, trackChanges);
        }
    }
}
