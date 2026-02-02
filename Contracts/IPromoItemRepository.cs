using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IPromoItemRepository
    {
        Task<ServiceResponseModel<List<PromoItem>>> GetAllPromoItems(bool trackChanges);

        Task<ServiceResponseModel<PromoItem>> AddPromoItem(PromoItem PromoItem, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemovePromoItem(PromoItem PromoItem);

        Task<ServiceResponseModel<PromoItem>> GetPromoItem(string PromoItemId, bool trackChanges);

        Task<ServiceResponseModel<PromoItem>> UpdatePromoItem(PromoItem newPromoItem, bool trackChanges);
    }
}
