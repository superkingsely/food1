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
    public class FinalCostRepository : RepositoryBase<FinalCost>, IFinalCostRepository
    {
        public FinalCostRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<FinalCost>> AddFinalCost(FinalCost shifts, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(shifts);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<FinalCost>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == shifts.Id),
                    Status = ResponseStatus.Success,
                    Message = "Report Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<FinalCost>()
                {
                    Message = "Failed to create Report",
                    Status = ResponseStatus.Failed
                };
            }
        }


        public async Task<ServiceResponseModel<List<FinalCost>>> AddMulti(List<FinalCost> shifts, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(shifts);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<List<FinalCost>>()
                {
                    // Data = await ListAll(trackChanges)
                    // .Include(c => c.Restaurant)
                    // .Where(c => c.RestaurantId == restaurantId)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Report Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<List<FinalCost>>()
                {
                    Message = "Failed to create Report",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<FinalCost> ListAllFinalCost (bool trackChanges)
        {
            return ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation);
                
               

        }

        public async Task<ServiceResponseModel<List<FinalCost>>> GetAllFinalCosts(DateTime? shiftStart, DateTime? shiftEnd, string restaurantId, bool trackChanges)
        {
            var FinalCosts = await ListAll(trackChanges)
                .Where(c => shiftStart <= c.ShiftStart  && shiftEnd >= c.ShiftEnd)
                .Where(c => c.RestaurantId == restaurantId )
                .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation)
                .Include(c => c.FoodCosts)
                .ThenInclude(c => c.Item)
                .Include(c => c.FoodCosts)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.FoodCosts)
                .ThenInclude(c => c.StoreLocation)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(FinalCosts.Count <= 0)
            {
                return new ServiceResponseModel<List<FinalCost>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<FinalCost>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<FinalCost>>()
                {
                    Message = "success",
                    Data = FinalCosts,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<FinalCost>>> GetAllFinalCostsByRestaurant(DateTime? shiftStart, DateTime? shiftEnd, string restaurantId, string storeLocationId, bool trackChanges)
        {
            var FinalCost = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (string.IsNullOrEmpty(storeLocationId) || c.StoreLocationId == storeLocationId))
                .Where(c => shiftStart <= c.ShiftStart && shiftEnd >= c.ShiftEnd)
                .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation)
                .Include(c => c.FoodCosts)
                .ThenInclude(c => c.Item)
                .Include(c => c.FoodCosts)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.FoodCosts)
                .ThenInclude(c => c.StoreLocation)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (FinalCost.Count <= 0)
            {
                return new ServiceResponseModel<List<FinalCost>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<FinalCost>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<FinalCost>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = FinalCost
                };
            }
        }

        public async Task<ServiceResponseModel<FinalCost>> GetFinalCost(string finalCostId, bool trackChanges)
        {
             var finalCost = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation)
                .Include(c => c.FoodCosts)
                .ThenInclude(c => c.Item)
                .Include(c => c.FoodCosts)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.FoodCosts)
                .ThenInclude(c => c.StoreLocation)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == finalCostId);

            if(finalCost is null)
            {
                return new ServiceResponseModel<FinalCost>()
                {
                    Message = "Shift Report not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<FinalCost>()
                {
                    Data = finalCost,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveFinalCost(FinalCost FinalCost)
        {
            if(!await Delete(FinalCost))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Failed to delete Shift Report",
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

        public async Task<ServiceResponseModel<FinalCost>> UpdateFinalCost(FinalCost FinalCost, bool trackChanges)
        {
            await Update(FinalCost);
            return await GetFinalCost(FinalCost.Id, trackChanges);
        }

        public async Task<ServiceResponseModel<bool>> RemoveFinalCosts(List <FinalCost> FinalCosts)
        {
            if (!await DeleteRange(FinalCosts))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete reports"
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

        public async Task<ServiceResponseModel<List<FinalCost>>> UpdateFinalCosts(List<FinalCost> FinalCosts, bool trackChanges)
        {

            var isAddedSuccessfully = await UpdateRange(FinalCosts);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<List<FinalCost>>()
                {
                    Status = ResponseStatus.Success,
                    Message = "Report Updated Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<List<FinalCost>>()
                {
                    Message = "Failed to update Reports",
                    Status = ResponseStatus.Failed
                };
            }
        }
    }
}
