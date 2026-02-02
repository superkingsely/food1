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
    public interface IStockTransferService
    {
        Task<ServiceResponseModel<List<GetStockTransferDto>>> GetAllStockTransfersByRestaurant(DateFilter model,string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetStockTransferDto>>> GetAllInTransit(DateFilter model, string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetStockTransferDto>> GetStockTransfer(string stockTransferId, bool trackChanges);

        Task<ServiceResponseModel<GetStockTransferDto>> AddStockTransfer(CreateStockTransferDto StockTransferDto, bool trackChanges);

        Task<ServiceResponseModel<GetStockTransferDto>> UpdateStockTransfer(string stockTransferId, UpdateStockTransferDto model);

        Task<ServiceResponseModel<GetStockTransferDto>> ToggleStockTransfer(string stockTransferId);
        Task<ServiceResponseModel<GetStockTransferDto>> AcceptStockTransfer(string stockTransferId, ApproveStockTransferDto model);
        Task<ServiceResponseModel<GetStockTransferDto>> CompleteStockTransfer(string stockTransferId, ApproveStockTransferDto model);
        Task<ServiceResponseModel<GetStockTransferDto>> RejectStockTransfer(string stockTransferId, ApproveStockTransferDto model);
        Task<ServiceResponseModel<GetStockTransferDto>> Complete(string stockTransferId, string userId);
       
    }
}
