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
    public class FoodCostReportRepository : RepositoryBase<FoodCostReport>, IFoodCostReportRepository
    {
        public FoodCostReportRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<FoodCostReport>> AddFoodCostReport(FoodCostReport FoodCostReport, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(FoodCostReport);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<FoodCostReport>()
                {
                    Data = await FindByCondition(c => c.Id == FoodCostReport.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<FoodCostReport>()
                {
                    Message = "Failed to create Shift Report",
                    Status = ResponseStatus.Failed
                };
            }
        }
        public async Task<ServiceResponseModel<List<FoodCostReport>>> AddMulti(List<FoodCostReport> units, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(units);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<List<FoodCostReport>>()
                {
                    // Data = await ListAll(trackChanges)
                    // .Include(c => c.Restaurant)
                    // .Where(c => c.RestaurantId == restaurantId)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Reports Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<List<FoodCostReport>>()
                {
                    Message = "Failed to create Reportss",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<FoodCostReport> ListAllFoodCostReport (bool trackChanges)
        {
            return ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation);
               

        }

        public async Task<ServiceResponseModel<List<FoodCostReport>>> GetAllFoodCostReports(DateFilter model, string restaurantId, bool trackChanges)
        {
            var foodCostReports = await ListAll(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
             .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom <= c.DateCreated  && model.DateTo >= c.DateCreated)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(foodCostReports.Count <= 0)
            {
                return new ServiceResponseModel<List<FoodCostReport>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<FoodCostReport>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<FoodCostReport>>()
                {
                    Message = "success",
                    Data = foodCostReports,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<FoodCostReport>>> GetAllFoodCostReportsByRestaurant(DateFilter model, string restaurantId, string storeLocationId,bool trackChanges)
        {
            var foodCostReport = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => c.StoreLocationId == storeLocationId)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom <= c.DateCreated  && model.DateTo >= c.DateCreated)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (foodCostReport.Count <= 0)
            {
                return new ServiceResponseModel<List<FoodCostReport>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<FoodCostReport>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<FoodCostReport>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = foodCostReport
                };
            }
        }

        public async Task<ServiceResponseModel<FoodCostReport>> GetFoodCostReport(string foodCostReportId, bool trackChanges)
        {
             var FoodCostReport = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == foodCostReportId);

            if(FoodCostReport is null)
            {
                return new ServiceResponseModel<FoodCostReport>()
                {
                    Message = "Shift Report not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<FoodCostReport>()
                {
                    Data = FoodCostReport,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveFoodCostReport(FoodCostReport FoodCostReport)
        {
            if(!await Delete(FoodCostReport))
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

        public async Task<ServiceResponseModel<FoodCostReport>> UpdateFoodCostReport(FoodCostReport FoodCostReport, bool trackChanges)
        {
            await Update(FoodCostReport);
            return await GetFoodCostReport(FoodCostReport.Id, trackChanges);
        }

        public async Task<ServiceResponseModel<List<FoodCostReport>>> UpdateFoodCostReports(List<FoodCostReport> foodCostReports, bool trackChanges)
        {
            var isAddedSuccessfully = await UpdateRange(foodCostReports);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<List<FoodCostReport>>()
                {
                    Status = ResponseStatus.Success,
                    Message = "Report Updated Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<List<FoodCostReport>>()
                {
                    Message = "Failed to update Reports",
                    Status = ResponseStatus.Failed
                };
            }
        }
    }
}
