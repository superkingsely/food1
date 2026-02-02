using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IPromotionRepository
    {
        Task<ServiceResponseModel<List<Promotion>>> GetAllPromotions(bool trackChanges);

        Task<ServiceResponseModel<Promotion>> AddPromotion(Promotion promotion, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemovePromotion(Promotion promotion);

        Task<ServiceResponseModel<Promotion>> GetPromotion(string promotionId, bool trackChanges);

        Task<ServiceResponseModel<Promotion>> UpdatePromotion(Promotion newPromotion, bool trackChanges);
    }
}
