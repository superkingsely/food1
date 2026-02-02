using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IOrderEmailService
    {
        Task SendEmailWithTemplate(string orderId, bool trackChanges);
        Task WhatsappEmailWithTemplate(string orderId, bool trackChanges);
        Task<ServiceResponseModel<bool>> TestEmail(string orderId, bool trackChanges);
        //Task<ServiceResponseModel<string>> SendOrderNotif(string revenueCenterId, string token);
    }
}
