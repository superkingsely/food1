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
    public class PurchaseOrderRepository : RepositoryBase<PurchaseOrder>, IPurchaseOrderRepository
    {
        public PurchaseOrderRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<PurchaseOrder>> AddPurchaseOrder(PurchaseOrder purchaseOrder, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(purchaseOrder);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<PurchaseOrder>()
                {
                    Data = await FindByCondition(c => c.Id == purchaseOrder.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<PurchaseOrder>()
                {
                    Message = "Failed to create purchase order",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<PurchaseOrder> ListAllPurchaseOrder (bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

        public async Task<ServiceResponseModel<List<PurchaseOrder>>> GetAllPurchaseOrders(bool trackChanges)
        {
            var purchaseOrders = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.DeliveryLocation)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.RequestedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.StoreLocation)
                .Include(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRequest)
                .ThenInclude(c => c.Item)
                .Include(c => c.PurchaseCosts)
                // .Include(c => c.Items)
                // .ThenInclude(c => c.PurchaseOrder)
                // .Include(c => c.Items)
                // .ThenInclude(c => c.UnitOfMeasurementRelationship)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(purchaseOrders.Count <= 0)
            {
                return new ServiceResponseModel<List<PurchaseOrder>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<PurchaseOrder>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<PurchaseOrder>>()
                {
                    Message = "success",
                    Data = purchaseOrders,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<PurchaseOrder>>> GetAllPurchaseOrdersByRestaurant(DateFilter model,string restaurantId, bool trackChanges)
        {
            var purchaseOrder = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.DeliveryLocation)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.RequestedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.StoreLocation)
                .Include(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRequest)
                .ThenInclude(c => c.Item)
                .Include(c => c.PurchaseCosts)
                // .Include(c => c.Items)
                // .ThenInclude(c => c.PurchaseOrder)
                // .Include(c => c.Items)
                // .ThenInclude(c => c.UnitOfMeasurementRelationship)
                .Where(c => c.RestaurantId == restaurantId )
                //.Where(c => c.Status.ToString() == status)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom <= c.DateCreated && model.DateTo >= c.DateCreated)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (purchaseOrder.Count <= 0)
            {
                return new ServiceResponseModel<List<PurchaseOrder>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<PurchaseOrder>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<PurchaseOrder>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = purchaseOrder
                };
            }
        }

        public async Task<ServiceResponseModel<List<PurchaseOrder>>> GetCompletedPurchaseOrders(DateFilter model,string restaurantId, bool trackChanges)
        {
            var purchaseOrder = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.DeliveryLocation)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.RequestedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.StoreLocation)
                .Include(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRequest)
                .ThenInclude(c => c.Item)
                .Include(c => c.PurchaseCosts)
                // .Include(c => c.Items)
                // .ThenInclude(c => c.PurchaseOrder)
                // .Include(c => c.Items)
                // .ThenInclude(c => c.UnitOfMeasurementRelationship)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => c.Status == PurchaseOrderStatus.Completed)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (purchaseOrder.Count <= 0)
            {
                return new ServiceResponseModel<List<PurchaseOrder>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<PurchaseOrder>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<PurchaseOrder>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = purchaseOrder
                };
            }
        }

        public async Task<ServiceResponseModel<List<PurchaseOrder>>> GetAllApprovedPurchaseOrdersByRestaurant(DateFilter model,string restaurantId, bool trackChanges)
        {
            var purchaseOrder = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.DeliveryLocation)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.RequestedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.StoreLocation)
                .Include(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRequest)
                .ThenInclude(c => c.Item)
                .Include(c => c.PurchaseCosts)
                // .Include(c => c.Items)
                // .ThenInclude(c => c.PurchaseOrder)
                // .Include(c => c.Items)
                // .ThenInclude(c => c.UnitOfMeasurementRelationship)
                .Where(c => c.Status == PurchaseOrderStatus.Completed)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (purchaseOrder.Count <= 0)
            {
                return new ServiceResponseModel<List<PurchaseOrder>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<PurchaseOrder>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<PurchaseOrder>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = purchaseOrder
                };
            }
        }

        public async Task<ServiceResponseModel<PurchaseOrder>> GetPurchaseOrder(string PurchaseOrderId, bool trackChanges)
        {
             var purchaseOrder = await ListAll(trackChanges)
               .Include(c => c.Restaurant)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.DeliveryLocation)
                .Include(c => c.StockRequest)
                .ThenInclude(c => c.RequestedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.StoreLocation)
                .Include(c => c.Restaurant)
                .ThenInclude(c => c.RestaurantSetting)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRequest)
                .ThenInclude(c => c.Item)
                .Include(c => c.PurchaseCosts)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                // .Include(c => c.Items)
                // .ThenInclude(c => c.PurchaseOrder)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == PurchaseOrderId);

            if(purchaseOrder is null)
            {
                return new ServiceResponseModel<PurchaseOrder>()
                {
                    Message = "purchase order not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<PurchaseOrder>()
                {
                    Data = purchaseOrder,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemovePurchaseOrder(PurchaseOrder purchaseOrder)
        {
            if(!await Delete(purchaseOrder))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "failed to delete purchase order",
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

        public async Task<ServiceResponseModel<PurchaseOrder>> UpdatePurchaseOrder(PurchaseOrder purchaseOrder, bool trackChanges)
        {
            await Update(purchaseOrder);
            return await GetPurchaseOrder(purchaseOrder.Id, trackChanges);
        }
    }
}
