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
    public class PromotionRepository : RepositoryBase<Promotion>, IPromotionRepository
    {
        public PromotionRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<Promotion>> AddPromotion(Promotion promotion, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(promotion);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Promotion>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == promotion.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Promotion>()
                {
                    Message = "Failed to create Promotion",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Promotion>>> GetAllPromotions(bool trackChanges)
        {
            var  promotions=  await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(promotions.Count <= 0)
            {
                return new ServiceResponseModel<List<Promotion>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Promotion>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Promotion>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = promotions
                };
            }
        }

        public async Task<ServiceResponseModel<Promotion>> GetPromotion(string promotionId, bool trackChanges)
        {
             var promotion = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == promotionId);

            if(promotion is null)
            {
                return new ServiceResponseModel<Promotion>()
                {
                    Message = "Promo not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Promotion>()
                {
                    Data = promotion,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemovePromotion(Promotion promotion)
        {
            if(!await Delete(promotion))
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

        public async Task<ServiceResponseModel<Promotion>> UpdatePromotion(Promotion newPromotion, bool trackChanges)
        {
            await Update(newPromotion);
            return await GetPromotion(newPromotion.Id, trackChanges);
        }
    }
}
