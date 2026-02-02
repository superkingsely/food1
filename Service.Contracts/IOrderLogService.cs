using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IOrderLogService
    {
        Task<ServiceResponseModel<List<GetOrderLogDto>>> GetAllOrderLogs(DateFilter model, string restaurantId, string revenueCenterId);
        Task<ServiceResponseModel<List<GetOrderLogDto>>> GetLogsByOrder(DateFilter model, string orderId, string restaurantId, string revenueCenterId);
    }
}
