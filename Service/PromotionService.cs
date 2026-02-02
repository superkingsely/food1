using AutoMapper;
using Contracts;
using CronEspresso.NETCore;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class PromotionService : IPromotionService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        
        public PromotionService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetPromotionDto>> AddPromotion(AddPromotionDto promotionDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(promotionDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPromotionDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if(promotionDto.PromoUseType == PromoUseType.Percent.ToString() && promotionDto.Value <= 0)
            {
                return new ServiceResponseModel<GetPromotionDto>()
                {
                    Message = "Percent Promo Must Have A Value",
                    Status = ResponseStatus.NotFound
                };

            }

            if(promotionDto.PromoUseType == PromoUseType.Amount.ToString() && promotionDto.Amount <= 0)
            {
                return new ServiceResponseModel<GetPromotionDto>()
                {
                    Message = "Amount Promo Must Have An Amount",
                    Status = ResponseStatus.NotFound
                };

            }

            var promotionToAdd = new Promotion()
            {
                Name = promotionDto.Name.Trim(),
                RestaurantId = promotionDto.RestaurantId,
                ExpiryDate = promotionDto.ExpiryDate,
                PromoDay = promotionDto.PromoDay,
                Value = promotionDto.Value,
                Amount = promotionDto.Amount,
                PromoType = promotionDto.PromoType,
                PromoUseType = promotionDto.PromoUseType
            };

            var itemsToAdd = new List<PromoItem> ();

            foreach (var item in promotionDto.PromoItems)
            {
                decimal promoPrice = 0; 

                var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges); 
                if(existingItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetPromotionDto>()
                    {
                        Message = $"Item with Id {item} Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                if(promotionDto.PromoUseType == PromoUseType.Percent.ToString())
                {
                    var price = existingItem.Data.SellingPrice * promotionDto.Value;
                    promoPrice = existingItem.Data.SellingPrice + price;
                }

                else 
                {
                    promoPrice = existingItem.Data.SellingPrice - promotionDto.Amount;
                }


                itemsToAdd.Add(new PromoItem()
                {
                    Name = promotionToAdd.Name,
                    ItemId = existingItem.Data.Id,
                    PromotionId = promotionToAdd.Id,
                    Price = promoPrice

                });

            }

            promotionToAdd.PromoItems = itemsToAdd;

            var createResult = await _repositoryManager.Promotion
                .AddPromotion(promotionToAdd, trackChanges);


            return new ServiceResponseModel<GetPromotionDto>()
            {
                Data = mapper.Map<GetPromotionDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetPromotionDto>> ValidatePromotion(string promotionId, bool trackChanges)
        {
            var result = await _repositoryManager.Promotion.GetPromotion(promotionId, trackChanges);
            
            if(result.Data.PromoDay != DateTime.Today.DayOfWeek)
            {
                return new ServiceResponseModel<GetPromotionDto>()
                {
                    Message = $"Promo is only Valid on {result.Data.PromoDay}",
                    Status = result.Status
                };
                
            }

            if(result.Data.ExpiryDate >= DateTime.UtcNow)
            {
                return new ServiceResponseModel<GetPromotionDto>()
                {
                    Message = "Promo has passed expiry date",
                    Status = result.Status
                };
                
            }

            return new ServiceResponseModel<GetPromotionDto>()
            {
                Data = mapper.Map<GetPromotionDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetPromotionDto>>> GetAllPromotions()
        {
            var promotions = await _repositoryManager.Promotion
                .GetAllPromotions(false);

            return new ServiceResponseModel<List<GetPromotionDto>>()
            {
                Data = mapper.Map<List<GetPromotionDto>>(promotions.Data),
                Message = promotions.Message,
                Status = promotions.Status
            };
        }

        public async Task<ServiceResponseModel<GetPromotionDto>> GetPromotion(string promotionId, bool trackChanges)
        {
            var result = await _repositoryManager.Promotion.GetPromotion(promotionId, trackChanges);

            return new ServiceResponseModel<GetPromotionDto>()
            {
                Data = mapper.Map<GetPromotionDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetPromotionDto>> TogglePromotion(string promotionId)
        {
            var checkForPromotion = await _repositoryManager.Promotion.GetPromotion(promotionId, true);

            if(checkForPromotion.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPromotionDto>()
                {
                    Message = "Promotion not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForPromotion.Data.IsActive = !checkForPromotion.Data.IsActive;
            var updateResult = await _repositoryManager.Promotion.UpdatePromotion(checkForPromotion.Data, true);

            return new ServiceResponseModel<GetPromotionDto>()
            {
                Data = mapper.Map<GetPromotionDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetPromotionDto>> UpdatePromotion(string promotionId, UpdatePromotionDto model)
        {
            var checkForPromotion = await _repositoryManager.Promotion.GetPromotion(promotionId, true);

            if(checkForPromotion.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPromotionDto>()
                {
                    Message = "Promotion does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // checkForPromotion.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForPromotion.Data.Name : model.Name;
            // checkForPromotion.Data.Description = String.IsNullOrWhiteSpace(model.Description) ? checkForPromotion.Data.Description : model.Description;
            // checkForPromotion.Data.KDSEnabled = model.KDSEnabled;
            // checkForPromotion.Data.IsQuickService = model.IsQuickService;
            // checkForPromotion.Data.isFineDining = model.isFineDining;
            // checkForPromotion.Data.Email = model.Email;
            // checkForPromotion.Data.ContactNumber = model.ContactNumber;
            // checkForPromotion.Data.TaxExclusive = model.TaxExclusive;
            checkForPromotion.Data.PromoDay = model.PromoDay;
            checkForPromotion.Data.ExpiryDate = model.ExpiryDate;

            var updateResult = await _repositoryManager.Promotion.UpdatePromotion(checkForPromotion.Data, true);


            return new ServiceResponseModel<GetPromotionDto>()
            {
                Data = mapper.Map<GetPromotionDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

    }
}
