using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IOrderChargeService
    {
        Task<ServiceResponseModel<List<GetOrderChargeDto>>> GetAllOrderCharge();
        Task<ServiceResponseModel<List<GetOrderChargeDto>>> GetAllOrderChargesByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOrderChargeDto>>> GetAllOrderChargesByRevCenterId(string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOrderChargeDto>>> GetActiveOrderChargesByRevCenterId(string restaurantId, string revCenterId, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<List<WhatsappOrderChargeDto>>> WhatsappActiveCharges(string restaurantId, string revCenterId, string sourceId, string serviceType, bool trackChanges);
        Task<ServiceResponseModel<List<GetOrderChargeDto>>> GetAllOrderChargesBySource(string restaurantId, string revCenterId, string sourceId, bool trackChanges);

        Task<ServiceResponseModel<GetOrderChargeDto>> GetOrderCharge(string orderChargeId, bool trackChanges);

        Task<ServiceResponseModel<GetOrderChargeDto>> AddOrderCharge(AddOrderChargeDto orderChargeDto, bool trackChanges);

        Task<ServiceResponseModel<GetOrderChargeDto>> ToggleOrderCharge(string orderChargeId);
    }
}
