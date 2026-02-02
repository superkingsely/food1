using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ItemPurchaseService : IItemPurchaseService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public ItemPurchaseService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetItemPurchaseDto>> AddItemPurchase(AddItemPurchaseDto itemPurchaseDto, bool trackChanges)
        {

            var itemPurchaseToAdd = new ItemPurchase()
            {
                Quantity = itemPurchaseDto.Quantity,
                PriceSold = itemPurchaseDto.PriceSold
            };

            var createResult = await _repositoryManager.ItemPurchase
                .AddItemPurchase(itemPurchaseToAdd, trackChanges);

            return new ServiceResponseModel<GetItemPurchaseDto>()
            {
                Data = mapper.Map<GetItemPurchaseDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemPurchaseDto>>> GetAllItemPurchase()
        {
            var itemPurchase = await _repositoryManager.ItemPurchase
                .GetAllItemPurchase(false);

            return new ServiceResponseModel<List<GetItemPurchaseDto>>()
            {
                Data = mapper.Map<List<GetItemPurchaseDto>>(itemPurchase.Data),
                Message = itemPurchase.Message,
                Status = itemPurchase.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemPurchaseDto>> GetItemPurchase(string itemPurchaseId, bool trackChanges)
        {
            var result = await _repositoryManager.ItemPurchase.GetItemPurchase(itemPurchaseId, trackChanges);

            return new ServiceResponseModel<GetItemPurchaseDto>()
            {
                Data = mapper.Map<GetItemPurchaseDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }
    }
}
