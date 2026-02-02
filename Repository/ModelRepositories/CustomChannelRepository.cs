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
    internal class CustomChannelRepository : RepositoryBase<CustomChannel>, ICustomChannelRepository
    {
        public CustomChannelRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<CustomChannel>> AddCustomChannel(CustomChannel customChannel, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(customChannel);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<CustomChannel>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == customChannel.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<CustomChannel>()
                {
                    Message = "Failed to create Custom Channel",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<CustomChannel>>> GetAllCustomChannel(bool trackChanges)
        {
            var customChannel = await ListAll(trackChanges)
                .Where(c => c.IsActive == true)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (customChannel.Count <= 0)
            {
                return new ServiceResponseModel<List<CustomChannel>>()
                {
                    Message = "No content",
                    Data = new List<CustomChannel>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<CustomChannel>>()
                {
                    Status = ResponseStatus.Success,
                    Data = customChannel,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<CustomChannel>>> GetAllChannelsByRestaurant(string restaurantId, bool trackChanges)
        {
            var customChannel = await ListAll(trackChanges)
            .Where(c => c.IsActive == true)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Where(c => c.RestaurantId == restaurantId )
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (customChannel.Count <= 0)
            {
                return new ServiceResponseModel<List<CustomChannel>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<CustomChannel>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<CustomChannel>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = customChannel
                };
            }
        }

        public async Task<ServiceResponseModel<List<CustomChannel>>> GetAllChannelsByRevenueCenter(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var CustomChannel = await ListAll(trackChanges)
                .Where(c => c.IsActive == true)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                //.Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .ToListAsync();

            if (CustomChannel.Count <= 0)
            {
                return new ServiceResponseModel<List<CustomChannel>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<CustomChannel>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<CustomChannel>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = CustomChannel
                };
            }
        }

        public async Task<ServiceResponseModel<CustomChannel>> GetCustomChannel(string customChannelId, bool trackChanges)
        {
            var customChannel = await ListAll(trackChanges) 
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == customChannelId);

            if (customChannel is null)
            {
                return new ServiceResponseModel<CustomChannel>()
                {
                    Message = "Custom Channel not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<CustomChannel>()
                {
                    Data = customChannel,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveCustomChannel(CustomChannel customChannel)
        {
            if (!await Delete(customChannel))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete Custom Channel"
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
        public async Task<ServiceResponseModel<bool>> RemoveCustomChannels(List<CustomChannel> customChannel)
        {
            if (!await DeleteRange(customChannel))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete Custom Channels"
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
        

        public async Task<ServiceResponseModel<CustomChannel>> UpdateCustomChannel(CustomChannel newCustomChannel, bool trackChanges)
        {
            await Update(newCustomChannel);
            return await GetCustomChannel(newCustomChannel.Id, trackChanges);
        }
    }
}
