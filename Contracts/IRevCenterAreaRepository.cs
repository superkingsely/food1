using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IRevCenterAreaRepository
    {
        Task<ServiceResponseModel<RevCenterArea>> AddToItem(RevCenterArea item, bool trackChanges);
        Task<ServiceResponseModel<RevCenterArea>> GetRevCenterArea(string revCenterAreaId, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveRevCenterArea(RevCenterArea source);
        Task<ServiceResponseModel<bool>> RemoveRevCenterAreas(List<RevCenterArea> sources);
        
    }
}
