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
    public class OrderLogService : IOrderLogService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        
        public OrderLogService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<List<GetOrderLogDto>>> GetLogsByOrder(DateFilter model, string slug, string restaurantId, string revenueCenterId)
        {
            var orderLogs = await _repositoryManager.OrderLog
                .GetLogsByOrder(model, slug, restaurantId, revenueCenterId, false);

            return new ServiceResponseModel<List<GetOrderLogDto>>()
            {
                Data = mapper.Map<List<GetOrderLogDto>>(orderLogs.Data),
                Message = orderLogs.Message,
                Status = orderLogs.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderLogDto>>> GetAllOrderLogs(DateFilter model, string restaurantId, string revenueCenterId)
        {
            var orderLogs = await _repositoryManager.OrderLog
                .GetAllOrderLogsByRestaurant(model, restaurantId, revenueCenterId, false);

            return new ServiceResponseModel<List<GetOrderLogDto>>()
            {
                Data = mapper.Map<List<GetOrderLogDto>>(orderLogs.Data),
                Message = orderLogs.Message,
                Status = orderLogs.Status
            };
        }



        

        
    }
	
}

