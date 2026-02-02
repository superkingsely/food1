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
    public class FoodCostRepository : RepositoryBase<FoodCost>, IFoodCostRepository
    {
        public FoodCostRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<FoodCost>> AddFoodCost(FoodCost FoodCost, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(FoodCost);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<FoodCost>()
                {
                    Data = await FindByCondition(c => c.Id == FoodCost.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<FoodCost>()
                {
                    Message = "Failed to create Food Costs",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<FoodCost>> AddFoodCosts(List<FoodCost> foodCost, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(foodCost);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<FoodCost>()
                {
                    //Data = await FindByCondition(c => c.Id == FoodCost.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<FoodCost>()
                {
                    Message = "Failed to create Food Costs",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<FoodCost> ListAllFoodCost (bool trackChanges)
        {
            return ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation);
               

        }

        public async Task<ServiceResponseModel<List<FoodCost>>> GetAllFoodCosts(bool trackChanges)
        {
            var FoodCosts = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(FoodCosts.Count <= 0)
            {
                return new ServiceResponseModel<List<FoodCost>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<FoodCost>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<FoodCost>>()
                {
                    Message = "success",
                    Data = FoodCosts,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<FoodCost>>> GetAllFoodCostsByRestaurant(DateFilter model, string restaurantId, bool trackChanges)
        {
            var FoodCost = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated  && model.DateTo.Value >= c.DateCreated)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (FoodCost.Count <= 0)
            {
                return new ServiceResponseModel<List<FoodCost>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<FoodCost>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<FoodCost>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = FoodCost
                };
            }
        }

        public async Task<ServiceResponseModel<FoodCost>> GetFoodCost(string FoodCostId, bool trackChanges)
        {
             var FoodCost = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == FoodCostId);

            if(FoodCost is null)
            {
                return new ServiceResponseModel<FoodCost>()
                {
                    Message = "Inventory Shift Log not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<FoodCost>()
                {
                    Data = FoodCost,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveFoodCost(FoodCost FoodCost)
        {
            if(!await Delete(FoodCost))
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

        public async Task<ServiceResponseModel<FoodCost>> UpdateFoodCost(FoodCost FoodCost, bool trackChanges)
        {
            await Update(FoodCost);
            return await GetFoodCost(FoodCost.Id, trackChanges);
        }
    }
}
