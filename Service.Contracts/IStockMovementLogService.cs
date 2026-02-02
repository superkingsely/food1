using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IStockMovementLogService
    {
        Task<ServiceResponseModel<List<GetStockMovementLogDto>>> GetAllStockMovementLogs();
        Task<ServiceResponseModel<List<GetStockMovementLogDto>>> GetAllStockMovementLogsByRestaurant(string restaurantId);

        Task<ServiceResponseModel<GetStockMovementLogDto>> GetStockMovementLog(string StockMovementLogId, bool trackChanges);
        Task<ServiceResponseModel<GetStockMovementLogDto>> AddStockMovementLog(List<AddStockMovementLogDto> locationDto, bool trackChanges);

        // Task<ServiceResponseModel<GetStockMovementLogDto>> AddStockMovementLog(AddStockMovementLogDto StockMovementLogDto, bool trackChanges);

        // Task<ServiceResponseModel<GetStockMovementLogDto>> UpdateStockMovementLog(string StockMovementLogId, UpdateStockMovementLogDto model);

        // Task<ServiceResponseModel<GetStockMovementLogDto>> ToggleStockMovementLog(string StockMovementLogId);

        //Stock Control

        Task<ServiceResponseModel<List<StockMovementLog>>> StockControl(string revenueCenterId, ItemOrder itemOrder, RestaurantSetting restaurantSetting, double quantity, bool trackChanges);
        Task<ServiceResponseModel<List<StockMovementLog>>> RefundOrder(string revenueCenterId, ItemOrder itemOrder, RestaurantSetting restaurantSetting, double quantity, bool trackChanges);
    }
}
