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
    internal class UnitOfMeasurementRelationshipRepository : RepositoryBase<UnitOfMeasurementRelationship>, IUnitOfMeasurementRelationshipRepository
    {
        public UnitOfMeasurementRelationshipRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<UnitOfMeasurementRelationship>> AddUOMR(UnitOfMeasurementRelationship uomr, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(uomr);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<UnitOfMeasurementRelationship>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == uomr.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<UnitOfMeasurementRelationship>()
                {
                    Message = "Failed to create Relationship",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<UnitOfMeasurementRelationship> ListAllRelationshipByUOM (string unitOfMeasurementId, string unitTwoId, bool trackChanges)
        {
            return ListAll(trackChanges)
            .Where(c => c.IsActive == true);
        }

        public async Task<ServiceResponseModel<List<UnitOfMeasurementRelationship>>> GetAllUOMR(bool trackChanges)
        {
            var staff = await ListAll(trackChanges)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.UnitTwo)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(staff.Count <= 0)
            {
                return new ServiceResponseModel<List<UnitOfMeasurementRelationship>>()
                {
                    Message = "No content",
                    Data = new List<UnitOfMeasurementRelationship>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<UnitOfMeasurementRelationship>>()
                {
                    Status = ResponseStatus.Success,
                    Data = staff,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<UnitOfMeasurementRelationship>>> GetAllUOMRByRes(string restaurantId, bool trackChanges)
        {
            var staff = await ListAll(trackChanges)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.UnitTwo)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(staff.Count <= 0)
            {
                return new ServiceResponseModel<List<UnitOfMeasurementRelationship>>()
                {
                    Message = "No content",
                    Data = new List<UnitOfMeasurementRelationship>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<UnitOfMeasurementRelationship>>()
                {
                    Status = ResponseStatus.Success,
                    Data = staff,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<UnitOfMeasurementRelationship>> GetUOMR(string UOMRId, bool trackChanges)
        {
            var uOMR = await ListAll(trackChanges)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.Restaurant)
                .Include(c => c.UnitTwo)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == UOMRId);
               

            if(uOMR is null)
            {
                return new ServiceResponseModel<UnitOfMeasurementRelationship>()
                {
                    Message = "Unit Of Measurement Relationship not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<UnitOfMeasurementRelationship>()
                {
                    Data = uOMR,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveUOMR(UnitOfMeasurementRelationship uom)
        {
            if(!await Delete(uom))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete relationship"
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

        public async Task<ServiceResponseModel<UnitOfMeasurementRelationship>> UpdateUOMR(UnitOfMeasurementRelationship newUOMR, bool trackChanges)
        {
            await Update(newUOMR);
            return await GetUOMR(newUOMR.Id, trackChanges);
        }

        
    }
}
