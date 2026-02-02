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
    public interface INombaRevenueCenterRepository
    {
        Task<ServiceResponseModel<NombaRevenueCenter>> AddNombaRevenueCenter(NombaRevenueCenter nombaRevenueCenter, bool trackChanges);
        IQueryable<NombaRevenueCenter> ListAllNombaRevenueCenter (bool trackChanges);

        Task<ServiceResponseModel<NombaRevenueCenter>> GetNombaRevenueCenter(string revenueCenterId, bool trackChanges);
    }
}
