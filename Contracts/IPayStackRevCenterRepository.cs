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
    public interface IPayStackRevCenterRepository
    {
        Task<ServiceResponseModel<PayStackRevCenter>> AddPayStackRevCenter(PayStackRevCenter payStackRevCenter, bool trackChanges);
        IQueryable<PayStackRevCenter> ListAllPayStackRevCenter (bool trackChanges);
        Task<ServiceResponseModel<PayStackRevCenter>> GetPayStackRevCenter(string revenueCenterId, bool trackChanges);
    }
}
