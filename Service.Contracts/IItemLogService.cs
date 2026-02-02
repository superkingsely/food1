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
    public interface IItemLogService
    {
        Task<ServiceResponseModel<List<GetItemLogDto>>> GetAllItemLogs(DateFilter model, string restaurantId, string revenueCenterId);
        Task<ServiceResponseModel<List<GetItemLogDto>>> GetLogsByItem(DateFilter model, string ItemId, string restaurantId, string revenueCenterId);
    }
}
