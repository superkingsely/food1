using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IFeatureItemsRepository
    {
        Task<ServiceResponseModel<List<FeatureItems>>> GetAllFeatureItems(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveFeatureItemss(List<FeatureItems> sources);
        
    }
}
