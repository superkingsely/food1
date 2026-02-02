using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IItemOrderService
    {
        Task<ServiceResponseModel<List<RefundItemDto>>> Refund(List<RefundItemDto> refundItems, string restaurantId, bool trackChanges);
    }
}
