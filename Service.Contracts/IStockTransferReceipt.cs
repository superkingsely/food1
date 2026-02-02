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
    public interface IStockTransferReceiptService
    {
        Task<ServiceResponseModel<List<GetStockTransferReceiptDto>>> GetAllStockTransferReceiptsByRestaurant(DateFilter model,string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetStockTransferReceiptDto>> GetStockTransferReceipt(string StockTransferReceiptId, bool trackChanges);

        Task<ServiceResponseModel<GetStockTransferReceiptDto>> AddStockTransferReceipt(AddStockTransferReceiptDto StockTransferReceiptDto, bool trackChanges);

        Task<ServiceResponseModel<GetStockTransferReceiptDto>> UpdateStockTransferReceipt(string StockTransferReceiptId, UpdateStockTransferReceiptDto model);

        Task<ServiceResponseModel<GetStockTransferReceiptDto>> ToggleStockTransferReceipt(string StockTransferReceiptId);
        Task<ServiceResponseModel<GetStockTransferReceiptDto>> AcceptStockTransferReceipt(string StockTransferReceiptId, AcceptStockTransferReceiptDto model);
        Task<ServiceResponseModel<GetStockTransferReceiptDto>> RejectStockTransferReceipt(string stockTransferReceiptId, RejectStockTransferDto model);

        Task<ServiceResponseModel<string>> GenId(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<GetStockTransferReceiptDto>> GetBySTRId(string sTRId, bool trackChanges);


    }
}
