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
    public class RestaurantRepository : RepositoryBase<Restaurant>, IRestaurantRepository
    {
        public RestaurantRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<Restaurant>> AddRestaurant(Restaurant restaurant, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(restaurant);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Restaurant>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == restaurant.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Restaurant>()
                {
                    Message = "Failed to create restaurant",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Restaurant>>> GetAllRestaurants(bool trackChanges)
        {
            var  restaurants=  await ListAll(trackChanges)
                .Include(c => c.RestaurantSetting)
                .Include(c => c.BannerImages)
                .Include(c => c.MobileImages)
                .Include(c => c.StockTeams)
                .Include(c => c.FeatureItems)
                .ThenInclude(c => c.Item)
                .Include(c => c.FeatureItems)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.OpeningHours)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(restaurants.Count <= 0)
            {
                return new ServiceResponseModel<List<Restaurant>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Restaurant>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Restaurant>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = restaurants
                };
            }
        }
        
        public async Task<ServiceResponseModel<List<Restaurant>>> GetWhatsappRestaurants(bool trackChanges)
        {
            var  restaurants=  await ListAll(trackChanges)
                .Where(c => c.WhatsappEnabled == true)
                .Include(c => c.RestaurantSetting)
                .Include(c => c.BannerImages)
                .Include(c => c.MobileImages)
                .Include(c => c.FeatureItems)
                .ThenInclude(c => c.Item)
                .Include(c => c.FeatureItems)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.OpeningHours)
                .Include(c => c.StockTeams)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(restaurants.Count <= 0)
            {
                return new ServiceResponseModel<List<Restaurant>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Restaurant>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Restaurant>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = restaurants
                };
            }
        }

        public async Task<ServiceResponseModel<List<Restaurant>>> GetPayoutRestaurants(bool trackChanges)
        {
            var  restaurants=  await ListAll(trackChanges)
                .Where(c => c.PayoutEnabled == true)
                .Include(c => c.RestaurantSetting)
                .Include(c => c.BannerImages)
                .Include(c => c.MobileImages)
                .Include(c => c.FeatureItems)
                .ThenInclude(c => c.Item)
                .Include(c => c.FeatureItems)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.OpeningHours)
                .Include(c => c.StockTeams)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(restaurants.Count <= 0)
            {
                return new ServiceResponseModel<List<Restaurant>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Restaurant>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Restaurant>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = restaurants
                };
            }
        }

        public async Task<ServiceResponseModel<Restaurant>> GetRestaurant(string restaurantId, bool trackChanges)
        {
            //var restaurant = await FindByCondition(c => c.Id == restaurantId, trackChanges);
            var restaurant = await ListAll(trackChanges)
               .Include(c => c.RestaurantSetting)
               .Include(c => c.BannerImages)
               .Include(c => c.MobileImages)
               .Include(c => c.FeatureItems)
               .ThenInclude(c => c.Item)
               .Include(c => c.FeatureItems)
               .ThenInclude(c => c.ItemClass)
               .Include(c => c.OpeningHours)
               .Include(c => c.StockTeams)
               .OrderByDescending(c => c.DateCreated)
               .FirstOrDefaultAsync(c => c.Id == restaurantId);

            if (restaurant is null)
            {
                return new ServiceResponseModel<Restaurant>()
                {
                    Message = "restaurant not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Restaurant>()
                {
                    Data = restaurant,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveRestaurant(Restaurant restaurant)
        {
            if(!await Delete(restaurant))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete"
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

        public async Task<ServiceResponseModel<Restaurant>> UpdateRestaurant(Restaurant newRestaurant, bool trackChanges)
        {
            await Update(newRestaurant);
            return await GetRestaurant(newRestaurant.Id, trackChanges);
        }
    }
}
