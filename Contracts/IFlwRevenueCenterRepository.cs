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
    public interface IFlwRevenueCenterRepository
    {
        Task<ServiceResponseModel<FlwRevenueCenter>> AddFlwRevenueCenter(FlwRevenueCenter flwRevenueCenter, bool trackChanges);
        IQueryable<FlwRevenueCenter> ListAllFlwRevenueCenter (bool trackChanges);

        Task<ServiceResponseModel<FlwRevenueCenter>> GetFlwRevenueCenter(string revenueCenterId, bool trackChanges);
    }
}
