using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IWemaRevCenterRepository
    {
        Task<ServiceResponseModel<WemaRevCenter>> AddWemaRevCenter(WemaRevCenter WemaRevCenter, bool trackChanges);
        IQueryable<WemaRevCenter> ListAllWemaRevCenter (bool trackChanges);
        Task<ServiceResponseModel<WemaRevCenter>> GetWemaRevCenter(string revenueCenterId, bool trackChanges);
    }
}
