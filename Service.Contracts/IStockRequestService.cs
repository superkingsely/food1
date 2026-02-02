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
    public interface IStockRequestService
    {
        Task<ServiceResponseModel<List<GetListStockRequestDto>>> GetAllStockRequestsByRestaurant(DateFilter model,string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetStockRequestDto>> GetStockRequest(string stockRequestId, bool trackChanges);

        Task<ServiceResponseModel<GetStockRequestDto>> AddStockRequest(AddStockRequestDto stockRequestDto, bool trackChanges);

        Task<ServiceResponseModel<GetStockRequestDto>> UpdateStockRequest(string stockRequestId, UpdateStockRequestDto model);

        Task<ServiceResponseModel<GetStockRequestDto>> ToggleStockRequest(string stockRequestId);
        Task<ServiceResponseModel<GetStockRequestDto>> AcceptStockRequest(string stockRequestId, ApproveStockRequestDto model);
        Task<ServiceResponseModel<GetStockRequestDto>> RejectStockRequest(string stockRequestId, StockRequestRemarkDto model);

         Task<ServiceResponseModel<GetStockRequestDto>> MakePending(string stockRequestId, EmailReceivers model);

        Task<ServiceResponseModel<GetStockRequestDto>> SaveDraft(string stockRequestId,UpdateStockRequestDto model);
    }
}
