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
    public interface IDiscountCodeService
    {
        Task<ServiceResponseModel<List<GetDiscountCodeDto>>> GetAllDiscountCodes();
        Task<ServiceResponseModel<List<GetDiscountCodeDto>>> GetAllDiscountCodesByRes(DateFilter model, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetDiscountCodeDto>>> GetAllUnExpired(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<GetDiscountCodeDto>> GetDiscountCode(string discountCodeId, bool trackChanges);
        Task<ServiceResponseModel<GetDiscountCodeDto>> AddDiscountCode(AddDiscountCodeDto modelToGenerateCodes,bool trackChanges);
        Task<ServiceResponseModel<GetDiscountCodeDto>> CheckValidityByCode(string code, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<GetDiscountCodeDto>> SetAsUsed(string discountCode, string orderId);
        Task<ServiceResponseModel<GetDiscountCodeDto>> AddUse(string discountCode, string orderId);

        Task<ServiceResponseModel<GetDiscountCodeDto>> ToggleDiscountCode(string discountCodeId);
        Task<ServiceResponseModel<GetDiscountCodeDto>> EditDiscountCode(string code, string restaurantId, EditDiscountCodeDto model, bool trackChanges);
    }
}
