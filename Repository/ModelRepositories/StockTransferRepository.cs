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
    public class StockTransferRepository : RepositoryBase<StockTransfer>, IStockTransferRepository
    {
        public StockTransferRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<StockTransfer>> AddStockTransfer(StockTransfer stockTransfer, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(stockTransfer);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<StockTransfer>()
                {
                    Data = await FindByCondition(c => c.Id == stockTransfer.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<StockTransfer>()
                {
                    Message = "Failed to create stock transfer",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<StockTransfer> ListAllStockTransfer (bool trackChanges)
        {
            return ListAll(trackChanges);
               
        }

        public async Task<ServiceResponseModel<List<StockTransfer>>> GetAllStockTransfers(bool trackChanges)
        {
            var StockTransfers = await ListAll(trackChanges)
                .Include(c => c.OriginatingTransferRequest)
                .Include(c => c.Restaurant)
                .Include(c => c.DestinationTransferRequest)
                // .Include(c => c.SenderLocation)
                // .Include(c => c.Vendor)
                // .Include(c => c.SenderRestaurant)
                // .Include(c => c.RequestedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .OrderByDescending(c => c.DateCreated)
                .Include(c => c.User)
                .ToListAsync();

            if(StockTransfers.Count <= 0)
            {
                return new ServiceResponseModel<List<StockTransfer>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockTransfer>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockTransfer>>()
                {
                    Message = "success",
                    Data = StockTransfers,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<StockTransfer>>> GetAllStockTransfersByRestaurant(DateFilter model, string restaurantId, bool trackChanges)
        {
            var StockTransfer = await ListAll(trackChanges)
                .Include(c => c.OriginatingTransferRequest)
                .Include(c => c.Restaurant)
                .Include(c => c.DestinationTransferRequest)
                // .Include(c => c.SenderLocation)
                // .Include(c => c.Vendor)
                // .Include(c => c.SenderRestaurant)
                // .Include(c => c.RequestedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.User)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom <= c.DateCreated && model.DateTo >= c.DateCreated)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (StockTransfer.Count <= 0)
            {
                return new ServiceResponseModel<List<StockTransfer>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockTransfer>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockTransfer>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = StockTransfer
                };
            }
        }

        public async Task<ServiceResponseModel<List<StockTransfer>>> GetAllInTransit(DateFilter model, string restaurantId, bool trackChanges)
        {
            var StockTransfer = await ListAll(trackChanges)
                .Include(c => c.OriginatingTransferRequest)
                .Include(c => c.Restaurant)
                .Include(c => c.DestinationTransferRequest)
                // .Include(c => c.SenderLocation)
                // .Include(c => c.Vendor)
                // .Include(c => c.SenderRestaurant)
                // .Include(c => c.RequestedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.User)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => c.Status == StockTransferStatus.InTransit)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (StockTransfer.Count <= 0)
            {
                return new ServiceResponseModel<List<StockTransfer>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockTransfer>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockTransfer>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = StockTransfer
                };
            }
        }

        public async Task<ServiceResponseModel<StockTransfer>> GetStockTransfer(string StockTransferId, bool trackChanges)
        {
             var StockTransfer = await ListAll(trackChanges)
                .Include(c => c.OriginatingTransferRequest)
                .Include(c => c.Restaurant)
                .Include(c => c.DestinationTransferRequest)
                // .Include(c => c.SenderLocation)
                // .Include(c => c.Vendor)
                // .Include(c => c.SenderRestaurant)
                // .Include(c => c.RequestedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurementRelationship)
                .Include(c => c.User)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == StockTransferId);

            if(StockTransfer is null)
            {
                return new ServiceResponseModel<StockTransfer>()
                {
                    Message = "stock transfer not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<StockTransfer>()
                {
                    Data = StockTransfer,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveStockTransfer(StockTransfer StockTransfer)
        {
            if(!await Delete(StockTransfer))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "failed to delete stock transfer",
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

        public async Task<ServiceResponseModel<StockTransfer>> UpdateStockTransfer(StockTransfer StockTransfer, bool trackChanges)
        {
            await Update(StockTransfer);
            return await GetStockTransfer(StockTransfer.Id, trackChanges);
        }
    }
}
