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
    public interface IRefundLogRepository
    {
        IQueryable<RefundLog> ListAllRefundLog (bool trackChanges);
        Task<ServiceResponseModel<List<RefundLog>>> GetAllRefundLogs(bool trackChanges);
        Task<ServiceResponseModel<List<RefundLog>>> GetAllRefundLogsByRestaurantId(DateFilter model, string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<RefundLog>> AddRefundLog(RefundLog refundLog, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveRefundLog(RefundLog refundLog);

        Task<ServiceResponseModel<RefundLog>> GetRefundLog(string RefundLogId, bool trackChanges);

        Task<ServiceResponseModel<RefundLog>> UpdateRefundLog(RefundLog newRefundLog, bool trackChanges);
    }
}
