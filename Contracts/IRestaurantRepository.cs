using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IRestaurantRepository
    {
        Task<ServiceResponseModel<List<Restaurant>>> GetAllRestaurants(bool trackChanges);
        Task<ServiceResponseModel<List<Restaurant>>> GetWhatsappRestaurants(bool trackChanges);
        Task<ServiceResponseModel<List<Restaurant>>> GetPayoutRestaurants(bool trackChanges);

        Task<ServiceResponseModel<Restaurant>> AddRestaurant(Restaurant restaurant, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveRestaurant(Restaurant restaurant);

        Task<ServiceResponseModel<Restaurant>> GetRestaurant(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<Restaurant>> UpdateRestaurant(Restaurant newRestaurant, bool trackChanges);
    }
}
