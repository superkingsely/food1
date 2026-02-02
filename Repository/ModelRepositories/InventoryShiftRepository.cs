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
    public class InventoryShiftRepository : RepositoryBase<InventoryShift>, IInventoryShiftRepository
    {
        public InventoryShiftRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<InventoryShift>> AddInventoryShift(InventoryShift inventoryShift, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(inventoryShift);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<InventoryShift>()
                {
                    Data = await FindByCondition(c => c.Id == inventoryShift.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<InventoryShift>()
                {
                    Message = "Failed to create Inventory Shift Log",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<InventoryShift>> AddInventoryShifts(List<InventoryShift> inventoryShift, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(inventoryShift);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<InventoryShift>()
                {
                    //Data = await FindByCondition(c => c.Id == inventoryShift.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<InventoryShift>()
                {
                    Message = "Failed to create Inventory Shift Logs",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<InventoryShift> ListAllInventoryShift (bool trackChanges)
        {
            return ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation);
               

        }

        public async Task<ServiceResponseModel<List<InventoryShift>>> GetAllInventoryShifts(bool trackChanges)
        {
            var inventoryShifts = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(inventoryShifts.Count <= 0)
            {
                return new ServiceResponseModel<List<InventoryShift>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<InventoryShift>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<InventoryShift>>()
                {
                    Message = "success",
                    Data = inventoryShifts,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<InventoryShift>>> GetAllInventoryShiftsByRestaurant(DateFilter model, string restaurantId, bool trackChanges)
        {
            var inventoryShift = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated  && model.DateTo.Value >= c.DateCreated)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (inventoryShift.Count <= 0)
            {
                return new ServiceResponseModel<List<InventoryShift>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<InventoryShift>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<InventoryShift>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = inventoryShift
                };
            }
        }

        public async Task<ServiceResponseModel<InventoryShift>> GetInventoryShift(string inventoryShiftId, bool trackChanges)
        {
             var InventoryShift = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == inventoryShiftId);

            if(InventoryShift is null)
            {
                return new ServiceResponseModel<InventoryShift>()
                {
                    Message = "Inventory Shift Log not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<InventoryShift>()
                {
                    Data = InventoryShift,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveInventoryShift(InventoryShift inventoryShift)
        {
            if(!await Delete(inventoryShift))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Failed to delete Inventory Shift Log",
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

        public async Task<ServiceResponseModel<InventoryShift>> UpdateInventoryShift(InventoryShift inventoryShift, bool trackChanges)
        {
            await Update(inventoryShift);
            return await GetInventoryShift(inventoryShift.Id, trackChanges);
        }
    }
}
