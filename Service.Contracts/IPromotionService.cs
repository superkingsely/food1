using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IPromotionService
    {
        Task<ServiceResponseModel<List<GetPromotionDto>>> GetAllPromotions();

        Task<ServiceResponseModel<GetPromotionDto>> GetPromotion(string promotionId, bool trackChanges);
    
        Task<ServiceResponseModel<GetPromotionDto>> ValidatePromotion(string promotionId, bool trackChanges);

        Task<ServiceResponseModel<GetPromotionDto>> AddPromotion(AddPromotionDto promotionDto, bool trackChanges);

        Task<ServiceResponseModel<GetPromotionDto>> UpdatePromotion(string promotionId, UpdatePromotionDto model);

        Task<ServiceResponseModel<GetPromotionDto>> TogglePromotion(string promotionId);
    }
}
