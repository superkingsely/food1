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
    internal class LoyaltyConfigRepository : RepositoryBase<LoyaltyConfig>, ILoyaltyConfigRepository
    {
        public LoyaltyConfigRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<LoyaltyConfig>> AddLoyaltyConfig(LoyaltyConfig loyaltyConfig, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(loyaltyConfig);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<LoyaltyConfig>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == loyaltyConfig.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<LoyaltyConfig>()
                {
                    Message = "Failed to create Loyalty Config",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<LoyaltyConfig>>> GetAllLoyaltyConfigByRes(string restaurantId, bool trackChanges)
        {
            var loyaltyConfig = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Restaurant)
                .Include(c => c.LoyaltyRev)
                .ThenInclude(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (loyaltyConfig.Count <= 0)
            {
                return new ServiceResponseModel<List<LoyaltyConfig>>()
                {
                    Message = "No content",
                    Data = new List<LoyaltyConfig>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<LoyaltyConfig>>()
                {
                    Status = ResponseStatus.Success,
                    Data = loyaltyConfig,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<LoyaltyConfig>>> GetValidLoyaltyConfigByRes(string restaurantId, bool trackChanges)
        {
            var loyaltyConfig = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c =>  c.ValidFrom <= DateTime.UtcNow && c.ValidTo >= DateTime.UtcNow)
                .Include(c => c.Restaurant)
                .Include(c => c.LoyaltyRev)
                .ThenInclude(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (loyaltyConfig.Count <= 0)
            {
                return new ServiceResponseModel<List<LoyaltyConfig>>()
                {
                    Message = "No content",
                    Data = new List<LoyaltyConfig>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<LoyaltyConfig>>()
                {
                    Status = ResponseStatus.Success,
                    Data = loyaltyConfig,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<LoyaltyConfig>>> GetAllLoyaltyConfigByRevCenter(string restaurantId, string revCenterId, bool trackChanges)
        {
            var loyaltyConfig = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c =>  c.ValidFrom <= DateTime.UtcNow && c.ValidTo >= DateTime.UtcNow)
                .Include(c => c.LoyaltyRev.Where(c => c.RevenueCenterId == revCenterId))
                .Include(c => c.Restaurant)
                .Include(c => c.LoyaltyRev)
                .ThenInclude(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (loyaltyConfig.Count <= 0)
            {
                return new ServiceResponseModel<List<LoyaltyConfig>>()
                {
                    Message = "No content",
                    Data = new List<LoyaltyConfig>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<LoyaltyConfig>>()
                {
                    Status = ResponseStatus.Success,
                    Data = loyaltyConfig,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<LoyaltyConfig>> GetLoyaltyConfig(string loyaltyConfigId, bool trackChanges)
        {
            var loyaltyConfig = await ListAll(trackChanges)
            .Include(c => c.Restaurant)
            .Include(c => c.LoyaltyRev)
            .ThenInclude(c => c.RevenueCenter)
            .OrderByDescending(c => c.DateCreated)
            .FirstOrDefaultAsync(c => c.Id == loyaltyConfigId); 

            if (loyaltyConfig is null)
            {
                return new ServiceResponseModel<LoyaltyConfig>()
                {
                    Message = "Loyalty Config not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<LoyaltyConfig>()
                {
                    Data = loyaltyConfig,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveLoyaltyConfig(LoyaltyConfig loyaltyConfig)
        {
            if (!await Delete(loyaltyConfig))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Loyalty Config"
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

        public async Task<ServiceResponseModel<LoyaltyConfig>> UpdateLoyaltyConfig(LoyaltyConfig newLoyaltyConfig, bool trackChanges)
        {
            await Update(newLoyaltyConfig);
            return await GetLoyaltyConfig(newLoyaltyConfig.Id, trackChanges);
        }
    }
}
