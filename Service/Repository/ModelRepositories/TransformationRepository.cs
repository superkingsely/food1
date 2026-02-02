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
    public class TransformationRepository : RepositoryBase<Transformation>, ITransformationRepository
    {
        public TransformationRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<Transformation>> AddTransformation(Transformation transformation, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(transformation);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Transformation>()
                {
                    Data = await FindByCondition(c => c.Id == transformation.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<Transformation>()
                {
                    Message = "Failed to create Transformation",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<Transformation> ListAllTransformation (bool trackChanges)
        {
            return ListAll(trackChanges);
               
        }

        public async Task<ServiceResponseModel<List<Transformation>>> GetAllTransformations(bool trackChanges)
        {
            var Transformations = await ListAll(trackChanges)
                .Include(c => c.StoreLocation)
                .Include(c => c.Restaurant)
                .Include(c => c.User)
                .Include(c => c.ApprovedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStore.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStore.StoreLocation)
                .Include(c => c.RevenueCenter)
                .Include(c => c.Recipe)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(Transformations.Count <= 0)
            {
                return new ServiceResponseModel<List<Transformation>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Transformation>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Transformation>>()
                {
                    Message = "success",
                    Data = Transformations,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<Transformation>>> GetAllTransformationsByRestaurant(DateFilter model, string restaurantId, bool trackChanges)
        {
            var transformation = await ListAll(trackChanges)
                .Include(c => c.StoreLocation)
                .Include(c => c.Restaurant)
                .Include(c => c.User)
                .Include(c => c.ApprovedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStore.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStore.StoreLocation)
                .Include(c => c.RevenueCenter)
                .Include(c => c.Recipe)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (transformation.Count <= 0)
            {
                return new ServiceResponseModel<List<Transformation>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Transformation>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Transformation>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = transformation
                };
            }
        }

        public async Task<ServiceResponseModel<Transformation>> GetTransformation(string TransformationId, bool trackChanges)
        {
             var transformation = await ListAll(trackChanges)
                .Include(c => c.StoreLocation)
                .Include(c => c.Restaurant)
                .Include(c => c.User)
                .Include(c => c.ApprovedBy)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStore.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemStore.StoreLocation)
                .Include(c => c.RevenueCenter)
                .Include(c => c.Recipe)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == TransformationId);

            if(transformation is null)
            {
                return new ServiceResponseModel<Transformation>()
                {
                    Message = "Transformation not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Transformation>()
                {
                    Data =transformation,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveTransformation(Transformation transformation)
        {
            if(!await Delete(transformation))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "failed to delete Transformation",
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

        public async Task<ServiceResponseModel<Transformation>> UpdateTransformation(Transformation transformation, bool trackChanges)
        {
            await Update(transformation);
            return await GetTransformation(transformation.Id, trackChanges);
        }
    }
}
