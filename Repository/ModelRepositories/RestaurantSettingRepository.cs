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
    public class RestaurantSettingRepository : RepositoryBase<RestaurantSetting>, IRestaurantSettingRepository
    {
        public RestaurantSettingRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<RestaurantSetting>> AddRestaurantSetting(RestaurantSetting restaurantSetting, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(restaurantSetting);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<RestaurantSetting>()
                {
                    Data = await FindByCondition(c => c.Id == restaurantSetting.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<RestaurantSetting>()
                {
                    Message = "Failed to create Setting",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<RestaurantSetting> ListAllRestaurantSetting (bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

        public async Task<ServiceResponseModel<List<RestaurantSetting>>> GetAllRestaurantSettings(bool trackChanges)
        {
            var restaurantSettings = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(restaurantSettings.Count <= 0)
            {
                return new ServiceResponseModel<List<RestaurantSetting>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<RestaurantSetting>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<RestaurantSetting>>()
                {
                    Message = "success",
                    Data = restaurantSettings,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<RestaurantSetting>>> GetAllRestaurantSettingsByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurantSetting = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId )
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (restaurantSetting.Count <= 0)
            {
                return new ServiceResponseModel<List<RestaurantSetting>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<RestaurantSetting>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<RestaurantSetting>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = restaurantSetting
                };
            }
        }

        public async Task<ServiceResponseModel<RestaurantSetting>> GetRestaurantSetting(string restaurantSettingId, bool trackChanges)
        {
             var restaurantSetting = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == restaurantSettingId);

            if(restaurantSetting is null)
            {
                return new ServiceResponseModel<RestaurantSetting>()
                {
                    Message = "Setting not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<RestaurantSetting>()
                {
                    Data = restaurantSetting,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<RestaurantSetting>> GetByRestaurant(string restaurantId, bool trackChanges)
        {
             var restaurantSetting = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.RestaurantId == restaurantId);

            if(restaurantSetting is null)
            {
                return new ServiceResponseModel<RestaurantSetting>()
                {
                    Message = "Setting not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<RestaurantSetting>()
                {
                    Data = restaurantSetting,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveRestaurantSetting(RestaurantSetting restaurantSetting)
        {
            if(!await Delete(restaurantSetting))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "failed to delete setting",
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

        public async Task<ServiceResponseModel<RestaurantSetting>> UpdateRestaurantSetting(RestaurantSetting restaurantSetting, bool trackChanges)
        {
            await Update(restaurantSetting);
            return await GetRestaurantSetting(restaurantSetting.Id, trackChanges);
        }
    }
}
