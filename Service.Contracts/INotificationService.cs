using Entities.DatabaseModels;
using Entities.DataTransferObjects;
//using Entities.DataTransferObjects.Integrations.Synergy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface INotificationService
    {
        Task<ServiceResponseModel<string>> SendOrderNotif(string revenueCenterId, Order order);
        
    }
}

