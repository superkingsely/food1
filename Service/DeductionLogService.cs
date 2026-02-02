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
    public class DeductionLogService : IDeductionLogService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        //public UserManager<BaseUser> UserManager { get; }
        public DeductionLogService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<List<GetDeductionLogDto>>> GetAllDeductionLogs(DateFilter model, string restaurantId, string storeLocationId, string activity, string itemId)
        {
            var DeductionLogs = await _repositoryManager.DeductionLog
                .GetAllDeductionLogsByRestaurant(model, restaurantId, storeLocationId, activity, itemId, false);

            return new ServiceResponseModel<List<GetDeductionLogDto>>()
            {
                Data = mapper.Map<List<GetDeductionLogDto>>(DeductionLogs.Data),
                Message = DeductionLogs.Message,
                Status = DeductionLogs.Status
            };
        }



        

        
    }
	
}

