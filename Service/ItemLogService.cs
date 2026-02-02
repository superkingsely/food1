using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Identity;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ItemLogService : IItemLogService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        
        public ItemLogService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<List<GetItemLogDto>>> GetLogsByItem(DateFilter model, string itemId, string restaurantId, string revenueCenterId)
        {
            var ItemLogs = await _repositoryManager.ItemLog
                .GetLogsByItem(model, itemId, restaurantId, revenueCenterId, false);

            return new ServiceResponseModel<List<GetItemLogDto>>()
            {
                Data = mapper.Map<List<GetItemLogDto>>(ItemLogs.Data),
                Message = ItemLogs.Message,
                Status = ItemLogs.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemLogDto>>> GetAllItemLogs(DateFilter model, string restaurantId, string revenueCenterId)
        {
            var ItemLogs = await _repositoryManager.ItemLog
                .GetAllItemLogsByRestaurant(model, restaurantId, revenueCenterId, false);

            return new ServiceResponseModel<List<GetItemLogDto>>()
            {
                Data = mapper.Map<List<GetItemLogDto>>(ItemLogs.Data),
                Message = ItemLogs.Message,
                Status = ItemLogs.Status
            };
        }



        

        
    }
	
}

