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
    public class NombaAccountService : INombaAccountService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public NombaAccountService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        //add payment account details for restaurant 
        public async Task<ServiceResponseModel<GetNombaAccountDto>> AddNombaAccount(AddNombaAccountDto nombaAccountDto, bool trackChanges)
        {

            var nombaAccountToAdd = new NombaAccount()
            {
               
                RestaurantId = nombaAccountDto.RestaurantId,
                AccountId = nombaAccountDto.AccountId,
                IsSubAccount = nombaAccountDto.IsSubAccount,
                ClientId = nombaAccountDto.ClientId,
                ClientSecret = nombaAccountDto.ClientSecret,

            };

            var revsToAdd = new List<NombaRevenueCenter> ();
            foreach(var rev in nombaAccountDto.RevenueCenters)
            {
                revsToAdd.Add(new NombaRevenueCenter ()
                {
                    NombaAccountId = nombaAccountToAdd.Id,
                    RevenueCenterId = rev.RevenueCenterId,
                    SubAccountId = rev.SubAccountId

                });
            }

            nombaAccountToAdd.RevenueCenters = revsToAdd;

            var flRevsToAdd = new List<FlwRevenueCenter> ();
            foreach(var rev in nombaAccountDto.FlwRevenueCenters)
            {
                flRevsToAdd.Add(new FlwRevenueCenter ()
                {
                    NombaAccountId = nombaAccountToAdd.Id,
                    RevenueCenterId = rev.RevenueCenterId,
                    SubAccountId = rev.SubAccountId

                });
            }

            nombaAccountToAdd.RevenueCenters = revsToAdd;

            var createResult = await _repositoryManager.NombaAccount
                .AddNombaAccount(nombaAccountToAdd, trackChanges);

            return new ServiceResponseModel<GetNombaAccountDto>()
            {
                Data = mapper.Map<GetNombaAccountDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        //add rev center for nomba sub account details 
        public async Task<ServiceResponseModel<GetNombaAccountDto>> AddRev(NombaRevDto revDto, bool trackChanges)
        {

            var nombaAccountToAdd = new NombaRevenueCenter()
            {
               
                RevenueCenterId = revDto.RevenueCenterId,
                NombaAccountId = revDto.NombaAccountId,
                SubAccountId = revDto.SubAccountId

            };
            

            var createResult = await _repositoryManager.NombaRevenueCenter.AddNombaRevenueCenter(nombaAccountToAdd, trackChanges);

            return new ServiceResponseModel<GetNombaAccountDto>()
            {
                //Data = mapper.Map<GetNombaAccountDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        //add rev center for flw sub account details 
        public async Task<ServiceResponseModel<GetNombaAccountDto>> AddFlwRev(NombaRevDto revDto, bool trackChanges)
        {

            var flwAccountToAdd = new FlwRevenueCenter()
            {
                RevenueCenterId = revDto.RevenueCenterId,
                NombaAccountId = revDto.NombaAccountId,
                SubAccountId = revDto.SubAccountId

            };


            var createResult = await _repositoryManager.FlwRevenueCenter.AddFlwRevenueCenter(flwAccountToAdd, trackChanges);

            return new ServiceResponseModel<GetNombaAccountDto>()
            {
                //Data = mapper.Map<GetNombaAccountDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }
        
        //add rev center for paystack sub account details 
        public async Task<ServiceResponseModel<GetNombaAccountDto>> AddPaystackRev(NombaRevDto revDto, bool trackChanges)
        {

            var paystackAccountToAdd = new PayStackRevCenter()
            {
                RevenueCenterId = revDto.RevenueCenterId,
                NombaAccountId = revDto.NombaAccountId,
                SubAccountId = revDto.SubAccountId

            };

            var createResult = await _repositoryManager.PayStackRevCenter.AddPayStackRevCenter(paystackAccountToAdd, trackChanges);

            return new ServiceResponseModel<GetNombaAccountDto>()
            {
                //Data = mapper.Map<GetNombaAccountDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetNombaAccountDto>> AddEmbedlyRev(NombaRevDto revDto, bool trackChanges)
        {

            var embedlyAccountToAdd = new EmbedlyRevCenter()
            {
                RevenueCenterId = revDto.RevenueCenterId,
                NombaAccountId = revDto.NombaAccountId,
                OrganizationMappingId = revDto.OrganizationMappingId

            };

            var createResult = await _repositoryManager.EmbedlyRevCenter.AddEmbedlyRevCenter(embedlyAccountToAdd, trackChanges);
            return new ServiceResponseModel<GetNombaAccountDto>()
            {
                //Data = mapper.Map<GetNombaAccountDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }





        public async Task<ServiceResponseModel<List<GetNombaAccountDto>>> GetAllNombaAccount()
        {
            var nombaAccount = await _repositoryManager.NombaAccount
                .GetAllNombaAccounts(false);

            return new ServiceResponseModel<List<GetNombaAccountDto>>()
            {
                Data = mapper.Map<List<GetNombaAccountDto>>(nombaAccount.Data),
                Message = nombaAccount.Message,
                Status = nombaAccount.Status
            };
        }

        public async Task<ServiceResponseModel<GetNombaAccountDto>> GetNombaAccount(string nombaAccountId, bool trackChanges)
        {
            var result = await _repositoryManager.NombaAccount.GetNombaAccount(nombaAccountId, trackChanges);

            return new ServiceResponseModel<GetNombaAccountDto>()
            {
                Data = mapper.Map<GetNombaAccountDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetNombaAccountDto>>> GetAllNombaAccountByRes(string restaurantId, string revCenterId)
        {
            var uOM = await _repositoryManager.NombaAccount
                .GetAllNombaAccountsByRestaurantId(restaurantId, revCenterId, false);

            return new ServiceResponseModel<List<GetNombaAccountDto>>()
            {
                Data = mapper.Map<List<GetNombaAccountDto>>(uOM.Data),
                Message = uOM.Message,
                Status = uOM.Status
            };
        }

        public async Task<ServiceResponseModel<GetNombaAccountDto>> ToggleNombaAccount(string nombaAccountId)
        {
            var checkForNombaAccount = await _repositoryManager.NombaAccount.GetNombaAccount(nombaAccountId, true);

            if (checkForNombaAccount.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetNombaAccountDto>()
                {
                    Message = "NombaAccount not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForNombaAccount.Data.IsActive = !checkForNombaAccount.Data.IsActive;
            var updateResult = await _repositoryManager.NombaAccount.UpdateNombaAccount(checkForNombaAccount.Data, true);

            return new ServiceResponseModel<GetNombaAccountDto>()
            {
                Data = mapper.Map<GetNombaAccountDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        // public async Task<ServiceResponseModel<GetNombaAccountDto>> UpdateNombaAccount(string nombaAccountId, AddNombaAccountDto model)
        // {
        //     var checkForNombaAccount = await _repositoryManager.NombaAccount.GetNombaAccount(nombaAccountId, true);

        //     if (checkForNombaAccount.Status == ResponseStatus.NotFound)
        //     {
        //         return new ServiceResponseModel<GetNombaAccountDto>()
        //         {
        //             Message = "NombaAccount does not exist",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

        //     checkForNombaAccount.Data.RestaurantId = String.IsNullOrWhiteSpace(model.RestaurantId) ? checkForNombaAccount.Data.RestaurantId : model.RestaurantId;
        //     checkForNombaAccount.Data.AccountId = String.IsNullOrWhiteSpace(model.AccountId) ? checkForNombaAccount.Data.AccountId : model.AccountId;
        //     checkForNombaAccount.Data.c = String.IsNullOrWhiteSpace(model.Category) ? checkForNombaAccount.Data.UnitCode : model.Category;


        //     var updateResult = await _repositoryManager.NombaAccount.UpdateNombaAccount(checkForNombaAccount.Data, true);


        //     return new ServiceResponseModel<GetNombaAccountDto>()
        //     {
        //         Data = mapper.Map<GetNombaAccountDto>(updateResult.Data),
        //         Message = updateResult.Message,
        //         Status = updateResult.Status
        //     };
        // }
    }
}
