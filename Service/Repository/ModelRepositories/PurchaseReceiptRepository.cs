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
    public class PurchaseReceiptRepository : RepositoryBase<PurchaseReceipt>, IPurchaseReceiptRepository
    {
        public PurchaseReceiptRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<PurchaseReceipt>> AddPurchaseReceipt(PurchaseReceipt purchaseReceipt, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(purchaseReceipt);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<PurchaseReceipt>()
                {
                    Data = await ListAll(trackChanges)
                    .Include(c => c.Restaurant)
                    .Include(c => c.ApprovedBy)
                    .Include(c => c.RejectedBy)
                    .Include(c => c.ReceivedBy)
                    .Include(c => c.Items)
                    .Include(c => c.PurchaseOrder.StockRequest.DeliveryLocation)
                    .Include(c => c.DeliveryLocation)
                    .Include(c => c.Items)
                    .ThenInclude(c => c.Item.InventoryUOM)
                    .Include(c => c.Items)
                    .ThenInclude(c => c.ItemPurchaseRequest.ItemRequest.Item.InventoryUOM)
                    .OrderByDescending(c => c.DateCreated)
                    .FirstOrDefaultAsync(c => c.Id == purchaseReceipt.Id),//await FindByCondition(c => c.Id == purchaseReceipt.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<PurchaseReceipt>()
                {
                    Message = "Failed to create purchase receipt",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<PurchaseReceipt> ListAllPurchaseReceipt (bool trackChanges)
        {
            return ListAll(trackChanges)
            .AsNoTracking()
            .Include(c => c.Items);
               

        }

        public async Task<ServiceResponseModel<List<PurchaseReceipt>>> GetAllPurchaseReceipts(bool trackChanges)
        {
            var purchaseReceipts = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.ReceivedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest)
                .ThenInclude(c => c.ItemRequest)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                //.ThenInclude(c => c.UnitOfMeasurementRelationship)
                .Include(c => c.PurchaseOrder.StockRequest.DeliveryLocation)
                .Include(c => c.PurchaseOrder.StockRequest.Vendor)
                .Include(c => c.PurchaseOrder.StockRequest)
                .Include(c => c.PurchaseOrder.Restaurant)
                .Include(c => c.PurchaseOrder)
                .Include(c => c.DeliveryLocation)
                .Include(c => c.Vendor)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.InventoryUOM)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest.ItemRequest.Item.InventoryUOM)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(purchaseReceipts.Count <= 0)
            {
                return new ServiceResponseModel<List<PurchaseReceipt>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<PurchaseReceipt>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<PurchaseReceipt>>()
                {
                    Message = "success",
                    Data = purchaseReceipts,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<PurchaseReceipt>>> GetAllPurchaseReceiptsByRestaurant(DateFilter model,string restaurantId, bool trackChanges)
        {
            var purchaseReceipt = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.ReceivedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest)
                .ThenInclude(c => c.ItemRequest)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                //.ThenInclude(c => c.UnitOfMeasurementRelationship)
                .Include(c => c.PurchaseOrder.StockRequest.DeliveryLocation)
                .Include(c => c.PurchaseOrder.StockRequest.Vendor)
                .Include(c => c.PurchaseOrder.StockRequest)
                .Include(c => c.PurchaseOrder.Restaurant)
                .Include(c => c.PurchaseOrder)
                .Include(c => c.DeliveryLocation)
                .Include(c => c.Vendor)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.InventoryUOM)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest.ItemRequest.Item.InventoryUOM)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom <= c.DateCreated && model.DateTo >= c.DateCreated)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (purchaseReceipt.Count <= 0)
            {
                return new ServiceResponseModel<List<PurchaseReceipt>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<PurchaseReceipt>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<PurchaseReceipt>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = purchaseReceipt
                };
            }
        }

        public async Task<ServiceResponseModel<List<PurchaseReceipt>>> GetAllPurchaseReceiptsByVendor(DateFilter model,string restaurantId, string vendorId, string storeLocationId,bool trackChanges)
        {
            var purchaseReceipt = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.ReceivedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest)
                .ThenInclude(c => c.ItemRequest)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                //.ThenInclude(c => c.UnitOfMeasurementRelationship)
                .Include(c => c.PurchaseOrder.StockRequest.DeliveryLocation)
                .Include(c => c.PurchaseOrder.StockRequest.Vendor)
                .Include(c => c.PurchaseOrder.StockRequest)
                .Include(c => c.PurchaseOrder.Restaurant)
                .Include(c => c.PurchaseOrder)
                .Include(c => c.DeliveryLocation)
                .Include(c => c.Vendor)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.InventoryUOM)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest.ItemRequest.Item.InventoryUOM)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => c.PurchaseOrder.StockRequest.DeliveryLocationId == storeLocationId)
                .Where(c => c.PurchaseOrder.StockRequest.VendorId == vendorId)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (purchaseReceipt.Count <= 0)
            {
                return new ServiceResponseModel<List<PurchaseReceipt>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<PurchaseReceipt>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<PurchaseReceipt>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = purchaseReceipt
                };
            }
        }

        public async Task<ServiceResponseModel<PurchaseReceipt>> GetPurchaseReceipt(string purchaseReceiptId, bool trackChanges)
        {
             var purchaseReceipt = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.ReceivedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest)
                .ThenInclude(c => c.ItemRequest)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                //.ThenInclude(c => c.UnitOfMeasurementRelationship)
                .Include(c => c.PurchaseOrder.StockRequest.DeliveryLocation)
                .Include(c => c.PurchaseOrder.StockRequest.Vendor)
                .Include(c => c.PurchaseOrder.StockRequest)
                .Include(c => c.PurchaseOrder.Restaurant)
                .Include(c => c.PurchaseOrder)
                .Include(c => c.DeliveryLocation)
                .Include(c => c.Vendor)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.InventoryUOM)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPurchaseRequest.ItemRequest.Item.InventoryUOM)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == purchaseReceiptId);

            if(purchaseReceipt is null)
            {
                return new ServiceResponseModel<PurchaseReceipt>()
                {
                    Message = "purchase receipt not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<PurchaseReceipt>()
                {
                    Data = purchaseReceipt,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemovePurchaseReceipt(PurchaseReceipt purchaseReceipt)
        {
            if(!await Delete(purchaseReceipt))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "failed to delete purchase receipt",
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

        public async Task<ServiceResponseModel<PurchaseReceipt>> UpdatePurchaseReceipt(PurchaseReceipt purchaseReceipt, bool trackChanges)
        {
            await Update(purchaseReceipt);
            return await GetPurchaseReceipt(purchaseReceipt.Id, trackChanges);
        }
    }
}
