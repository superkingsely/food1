using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IStockLogService
    {
        Task<ServiceResponseModel<List<GetStockLogDto>>> GetAllStockLogsByRestaurant(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetStockLogDto>> GetStockLog(string StockLogId, bool trackChanges);

        //Task<ServiceResponseModel<GetStockLogDto>> AddStockLog(AddStockLogDto StockLogDto, bool trackChanges);

        //Task<ServiceResponseModel<GetStockLogDto>> UpdateStockLog(string StockLogId, UpdateStockLogDto model);

        Task<ServiceResponseModel<GetStockLogDto>> ToggleStockLog(string StockLogId);
       
    }
}
