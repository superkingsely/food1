using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
	public interface IDiscountCodeRepository
	{
        Task<ServiceResponseModel<List<DiscountCode>>> GetAllDiscountCodes(bool trackChanges);
        Task<ServiceResponseModel<List<DiscountCode>>> GetAllDiscountCodesByRes(DateFilter model, string restaurantId,bool trackChanges);
        Task<ServiceResponseModel<List<DiscountCode>>> GetAllUnExpired(string restaurantId,bool trackChanges);

        Task<ServiceResponseModel<DiscountCode>> AddDiscountCode(DiscountCode discountCode, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveDiscountCode(DiscountCode discountCode);

        Task<ServiceResponseModel<DiscountCode>> GetDiscountCode(string discountCodeId, bool trackChanges);

        Task<ServiceResponseModel<DiscountCode>> UpdateDiscountCode(DiscountCode newDiscountCode, bool trackChanges);

        Task<ServiceResponseModel<DiscountCode>> GetDiscountCodeByCode(string code, bool trackChanges);
        Task<ServiceResponseModel<DiscountCode>> CheckValidityByCode(string code, string restaurantId, bool trackChanges);

    }
}

