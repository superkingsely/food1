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
    public interface IDeductionLogService
    {
        Task<ServiceResponseModel<List<GetDeductionLogDto>>> GetAllDeductionLogs(DateFilter model, string restaurantId, string storeLocationId, string activity, string itemId);
    }
}
