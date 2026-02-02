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
    public class StockTransferReceiptRepository : RepositoryBase<StockTransferReceipt>, IStockTransferReceiptRepository
    {
        public StockTransferReceiptRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<StockTransferReceipt>> AddStockTransferReceipt(StockTransferReceipt stockTransferReceipt, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(stockTransferReceipt);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<StockTransferReceipt>()
                {
                    Data = await ListAll(trackChanges)
                    .Include(c => c.ApprovedBy)
                    .Include(c => c.RejectedBy)
                    .Include(c => c.Restaurant)
                    .Include(c => c.StoreLocation)
                    .Include(c => c.OriginLocation)
                    .Include(c => c.StockTransfer)
                    .ThenInclude(c => c.Items)
                    .Include(c => c.ReceivedBy)
                    .Include(c => c.Items)
                    .ThenInclude(c => c.ItemStockTransfer.Item)
                    .Include(c => c.Items)
                    .ThenInclude(c => c.ItemStockTransfer.UnitOfMeasurement)
                    .Include(c => c.Items)
                    .ThenInclude(c => c.Item)
                    .ThenInclude(c => c.InventoryUOM)
                    .Include(c => c.Items)
                    .ThenInclude(c => c.Item)
                    .ThenInclude(c => c.UnitOfMeasurement)
                    .FirstOrDefaultAsync(c => c.Id == stockTransferReceipt.Id),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<StockTransferReceipt>()
                {
                    Message = "Failed to create stock transfer receipt",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<StockTransferReceipt> ListAllStockTransferReceipt (bool trackChanges)
        {
            return ListAll(trackChanges);
               
        }

        public async Task<ServiceResponseModel<List<StockTransferReceipt>>> GetAllStockTransferReceipts(bool trackChanges)
        {
            var StockTransferReceipts = await ListAll(trackChanges)
                .Include(c => c.ApprovedBy)
                 .Include(c => c.RejectedBy)
                .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation)
                .Include(c => c.OriginLocation.Restaurant)
                .Include(c => c.StockTransfer)
                .ThenInclude(c => c.Items)
                .Include(c => c.ReceivedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStockTransfer.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStockTransfer.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.InventoryUOM)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.UnitOfMeasurement)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(StockTransferReceipts.Count <= 0)
            {
                return new ServiceResponseModel<List<StockTransferReceipt>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockTransferReceipt>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockTransferReceipt>>()
                {
                    Message = "success",
                    Data = StockTransferReceipts,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<StockTransferReceipt>>> GetAllStockTransferReceiptsByRestaurant(DateFilter model, string restaurantId, bool trackChanges)
        {
            var StockTransferReceipt = await ListAll(trackChanges)
               .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation)
                .Include(c => c.OriginLocation)
                .Include(c => c.StockTransfer)
                .ThenInclude(c => c.Items)
                .Include(c => c.ReceivedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStockTransfer.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStockTransfer.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.InventoryUOM)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom <= c.DateCreated && model.DateTo >= c.DateCreated)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (StockTransferReceipt.Count <= 0)
            {
                return new ServiceResponseModel<List<StockTransferReceipt>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockTransferReceipt>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockTransferReceipt>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = StockTransferReceipt
                };
            }
        }


        public async Task<ServiceResponseModel<List<StockTransferReceipt>>> GetByRequestId(string transferId, bool trackChanges)
        {
            var StockTransferReceipt = await ListAll(trackChanges)
               .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation)
                .Include(c => c.OriginLocation)
                .Include(c => c.StockTransfer)
                .ThenInclude(c => c.Items)
                .Include(c => c.ReceivedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStockTransfer.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStockTransfer.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.InventoryUOM)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Where(c => c.StockTransferId == transferId)
                //.Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (StockTransferReceipt.Count <= 0)
            {
                return new ServiceResponseModel<List<StockTransferReceipt>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockTransferReceipt>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockTransferReceipt>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = StockTransferReceipt
                };
            }
        }

        public async Task<ServiceResponseModel<List<StockTransferReceipt>>> GetBySTRId(string sTRId, bool trackChanges)
        {
            var StockTransferReceipt = await ListAll(trackChanges)
               .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation)
                .Include(c => c.OriginLocation)
                .Include(c => c.StockTransfer)
                .ThenInclude(c => c.Items)
                .Include(c => c.ReceivedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStockTransfer.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStockTransfer.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.InventoryUOM)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Where(c => c.STRId == sTRId)
                //.Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (StockTransferReceipt.Count <= 0)
            {
                return new ServiceResponseModel<List<StockTransferReceipt>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockTransferReceipt>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockTransferReceipt>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = StockTransferReceipt
                };
            }
        }

        public async Task<ServiceResponseModel<StockTransferReceipt>> GetStockTransferReceipt(string stockTransferReceiptId, bool trackChanges)
        {
             var stockTransferReceipt = await ListAll(trackChanges)
               .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation)
                .Include(c => c.OriginLocation.Restaurant)
                .Include(c => c.StockTransfer)
                .ThenInclude(c => c.Items)
                .Include(c => c.ReceivedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStockTransfer)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurementRelationship)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStockTransfer.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStockTransfer.UnitOfMeasurementRelationship)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.InventoryUOM)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == stockTransferReceiptId);

            if(stockTransferReceipt is null)
            {
                return new ServiceResponseModel<StockTransferReceipt>()
                {
                    Message = "stock transfer receipt not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<StockTransferReceipt>()
                {
                    Data = stockTransferReceipt,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveStockTransferReceipt(StockTransferReceipt StockTransferReceipt)
        {
            if(!await Delete(StockTransferReceipt))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "failed to delete stock transfer receipt",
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

        public async Task<ServiceResponseModel<StockTransferReceipt>> UpdateStockTransferReceipt(StockTransferReceipt StockTransferReceipt, bool trackChanges)
        {
            await Update(StockTransferReceipt);
            return await GetStockTransferReceipt(StockTransferReceipt.Id, trackChanges);
        }
    }
}
