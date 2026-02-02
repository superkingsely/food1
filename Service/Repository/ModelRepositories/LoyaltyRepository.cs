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
    internal class LoyaltyRepository : RepositoryBase<Loyalty>, ILoyaltyRepository
    {
        public LoyaltyRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<Loyalty>> AddLoyalty(Loyalty loyalty, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(loyalty);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Loyalty>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == loyalty.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Loyalty>()
                {
                    Message = "Failed to create Loyalty",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Loyalty>>> GetAllLoyaltyByRes(string restaurantId, bool trackChanges)
        {
            var loyalty = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Restaurant)
                .Include(c => c.Customer)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (loyalty.Count <= 0)
            {
                return new ServiceResponseModel<List<Loyalty>>()
                {
                    Message = "No content",
                    Data = new List<Loyalty>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<Loyalty>>()
                {
                    Status = ResponseStatus.Success,
                    Data = loyalty,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<Loyalty>> GetLoyalty(string loyaltyId, bool trackChanges)
        {
            var loyalty = await ListAll(trackChanges)
            .Include(c => c.Restaurant)
            .Include(c => c.Customer)
            .OrderByDescending(c => c.DateCreated)
            .FirstOrDefaultAsync(c => c.Id == loyaltyId); 

            if (loyalty is null)
            {
                return new ServiceResponseModel<Loyalty>()
                {
                    Message = "Loyalty not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Loyalty>()
                {
                    Data = loyalty,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<Loyalty>> GetLoyaltyByCustomer(string customerId, string restaurantId, bool trackChanges)
        {
            var loyalty = await ListAll(trackChanges)
            .Include(c => c.Restaurant)
            .Include(c => c.Customer)
            .OrderByDescending(c => c.DateCreated)
            //.Where(c => c.RestaurantId == restaurantId)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId &&  c.RestaurantId == restaurantId); 

            if (loyalty is null)
            {
                return new ServiceResponseModel<Loyalty>()
                {
                    Message = "Loyalty not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Loyalty>()
                {
                    Data = loyalty,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveLoyalty(Loyalty loyalty)
        {
            if (!await Delete(loyalty))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Loyalty"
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

        public async Task<ServiceResponseModel<Loyalty>> UpdateLoyalty(Loyalty newLoyalty, bool trackChanges)
        {
            await Update(newLoyalty);
            return await GetLoyalty(newLoyalty.Id, trackChanges);
        }
    }
}
