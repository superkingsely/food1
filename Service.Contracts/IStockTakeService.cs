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
    public interface IStockTakeService
    {
        Task<ServiceResponseModel<List<GetStockTakeDto>>> GetAllStockTakes();
        Task<ServiceResponseModel<List<GetStockTakeDto>>> GetAllStockTakesByRestaurant(DateFilter model, string restaurantId);

        Task<ServiceResponseModel<GetStockTakeDto>> GetStockTake(string StockTakeId, bool trackChanges);

        Task<ServiceResponseModel<GetStockTakeDto>> AddStockTake(AddStockTakeDto StockTakeDto, bool trackChanges);
        Task<ServiceResponseModel<GetStockAdjustmentDto>> StockAdjustment(StockAdjustmentDto model);

        Task<ServiceResponseModel<GetStockTakeDto>> AcceptStockTake(string stockTakeId, string approvedById);
        Task<ServiceResponseModel<GetStockTakeDto>> VoidStockTake(string stockTakeId, string rejectedById);
        Task<ServiceResponseModel<GetStockTakeDto>> DraftStockTake(string stockTakeId);

        Task<ServiceResponseModel<GetStockTakeDto>> UpdateStockTake(string StockTakeId, UpdateStockTakeDto model);

        Task<ServiceResponseModel<GetStockTakeDto>> ToggleStockTake(string StockTakeId);
    }
}
