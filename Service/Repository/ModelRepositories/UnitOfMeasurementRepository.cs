using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    internal class UnitOfMeasurementRepository : RepositoryBase<UnitOfMeasurement>, IUnitOfMeasurementRepository
    {
        public UnitOfMeasurementRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<UnitOfMeasurement>> AddUnitOfMeasurement(UnitOfMeasurement unitOfMeasurement, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(unitOfMeasurement);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<UnitOfMeasurement>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == unitOfMeasurement.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<UnitOfMeasurement>()
                {
                    Message = "Failed to create UnitOfMeasurement",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<UnitOfMeasurement>>> AddMultipleUnits(string restaurantId, List<UnitOfMeasurement> units, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(units);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<List<UnitOfMeasurement>>()
                {
                    Data = await ListAll(trackChanges)
                    .Include(c => c.Restaurant)
                    .Where(c => c.RestaurantId == restaurantId)
                    .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "units Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<List<UnitOfMeasurement>>()
                {
                    Message = "Failed to create Units",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<UnitOfMeasurement>>> GetAllUnitOfMeasurement(bool trackChanges)
        {
            var unitOfMeasurement = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (unitOfMeasurement.Count <= 0)
            {
                return new ServiceResponseModel<List<UnitOfMeasurement>>()
                {
                    Message = "No content",
                    Data = new List<UnitOfMeasurement>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<UnitOfMeasurement>>()
                {
                    Status = ResponseStatus.Success,
                    Data = unitOfMeasurement,
                    Message = "success"
                };
            }
        }
        public async Task<ServiceResponseModel<List<UnitOfMeasurement>>> GetAllUOMByRes(string restaurantId, bool isActive, bool trackChanges)
        {
            var staff = await ListAll(trackChanges)
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(staff.Count <= 0)
            {
                return new ServiceResponseModel<List<UnitOfMeasurement>>()
                {
                    Message = "No content",
                    Data = new List<UnitOfMeasurement>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<UnitOfMeasurement>>()
                {
                    Status = ResponseStatus.Success,
                    Data = staff,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<UnitOfMeasurement>> GetUnitOfMeasurement(string unitOfMeasurementId, bool trackChanges)
        {
            var unitOfMeasurement = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == unitOfMeasurementId);

            if (unitOfMeasurement is null)
            {
                return new ServiceResponseModel<UnitOfMeasurement>()
                {
                    Message = "UnitOfMeasurement not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<UnitOfMeasurement>()
                {
                    Data = unitOfMeasurement,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveUnitOfMeasurement(UnitOfMeasurement unitOfMeasurement)
        {
            if (!await Delete(unitOfMeasurement))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete unitofmeasurement"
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

        public async Task<ServiceResponseModel<UnitOfMeasurement>> UpdateUnitOfMeasurement(UnitOfMeasurement newUnitOfMeasurement, bool trackChanges)
        {
            await Update(newUnitOfMeasurement);
            return await GetUnitOfMeasurement(newUnitOfMeasurement.Id, trackChanges);
        }
    }
}
