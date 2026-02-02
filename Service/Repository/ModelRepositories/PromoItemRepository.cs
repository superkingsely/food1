using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    public class PromoItemRepository : RepositoryBase<PromoItem>, IPromoItemRepository
    {
        public PromoItemRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<PromoItem>> AddPromoItem(PromoItem promoItem, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(promoItem);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<PromoItem>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == promoItem.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<PromoItem>()
                {
                    Message = "Failed to create Promo Item",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<PromoItem>>> GetAllPromoItems(bool trackChanges)
        {
            var  promoItems=  await ListAll(trackChanges)
                .Include(c => c.Promotion)
                .Include(c => c.Item)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(promoItems.Count <= 0)
            {
                return new ServiceResponseModel<List<PromoItem>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<PromoItem>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<PromoItem>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = promoItems
                };
            }
        }

        public async Task<ServiceResponseModel<PromoItem>> GetPromoItem(string promoItemId, bool trackChanges)
        {
             var PromoItem = await ListAll(trackChanges)
                .Include(c => c.Promotion)
                .Include(c => c.Item)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == promoItemId);

            if(PromoItem is null)
            {
                return new ServiceResponseModel<PromoItem>()
                {
                    Message = "Promo Item not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<PromoItem>()
                {
                    Data = PromoItem,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemovePromoItem(PromoItem promoItem)
        {
            if(!await Delete(promoItem))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete"
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Message = "success",
                    Data = true
                };
            }
        }

        public async Task<ServiceResponseModel<PromoItem>> UpdatePromoItem(PromoItem newPromoItem, bool trackChanges)
        {
            await Update(newPromoItem);
            return await GetPromoItem(newPromoItem.Id, trackChanges);
        }
    }
}
