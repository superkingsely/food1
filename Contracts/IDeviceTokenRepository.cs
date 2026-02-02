using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IDeviceTokenRepository
    {
        Task<ServiceResponseModel<DeviceToken>> AddTokens(List<DeviceToken> deviceToken);
        Task<ServiceResponseModel<bool>> RemoveDeviceTokens(List<DeviceToken> sources);
        
    }
}
