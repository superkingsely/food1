using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IItemLocationRepository
    {
        Task<ServiceResponseModel<ItemLocation>> AddItemLocation(ItemLocation order, bool trackChanges);

        Task<ServiceResponseModel<ItemLocation>> GetItemLocation(string ItemLocationId, bool trackChanges);
        Task<ServiceResponseModel<List<ItemLocation>>> GetAllItemLocations(bool trackChanges);

 
        Task<ServiceResponseModel<bool>> RemoveItemLocation(ItemLocation ItemLocation);
        Task<ServiceResponseModel<bool>> RemoveItemLocations(List<ItemLocation> sources);

      
        Task<ServiceResponseModel<ItemLocation>> UpdateItemLocation(ItemLocation newItemLocation, bool trackChanges);

        IQueryable<ItemLocation> GetLocations(bool trackChanges);
    }
}
