using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IClassRevenueCenterRepository
    {
        Task<ServiceResponseModel<bool>> RemoveClassRevenueCenters(List<ClassRevenueCenter> sources);
        
    }
}
