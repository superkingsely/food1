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
    public class WhatsappAccountService : IWhatsappAccountService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IWhatsappService _whatsappService;
        private readonly IWhatsappBusinessService _whatsappBusinessService;
        private readonly IMapper mapper;

        public WhatsappAccountService(IRepositoryManager repositoryManager, IWhatsappBusinessService whatsappBusinessService, IWhatsappService whatsappService , IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _whatsappService = whatsappService;
            _whatsappBusinessService = whatsappBusinessService;
            this.mapper = mapper;
        }

        //Register Whatsapp Business Account
        public async Task<ServiceResponseModel<GetWhatsappAccountDto>> AddWhatsappAccount(AddWhatsappAccountDto model, bool trackChanges)
        {

            var get_Business_Token = await _whatsappBusinessService.GetBusinessToken(model.Code, default);
            if (get_Business_Token.Data.Business_Token == null)
            {
                return new ServiceResponseModel<GetWhatsappAccountDto>()
                {
                    Message = "Failed To Get Whatsapp Business Token",
                    Status = ResponseStatus.Failed
                };
            }

            var token = get_Business_Token.Data.Business_Token;

            var add_To_WebHooks = await _whatsappBusinessService.AddToWebhook(token, model.WabaId, default);
            if (add_To_WebHooks != true)
            {
                return new ServiceResponseModel<GetWhatsappAccountDto>()
                {
                    Message = "Failed To Add To Webhooks",
                    Status = ResponseStatus.Failed
                };
            }

            var register_number = await _whatsappBusinessService.RegisterPhoneNumber(token, model.PhoneNumberId, new RegisterPhoneNumber()
            {
                PhoneNumber = model.PhoneNumber,
                Pin = "610191"

            });

            if (register_number != true)
            {
                return new ServiceResponseModel<GetWhatsappAccountDto>()
                {
                    Message = "Failed To Register Whatsapp Phone Number",
                    Status = ResponseStatus.Failed
                };
            }

            // await _whatsappService.SendMessage(model.BusinessId, new SendWhatsappMessage()
            //         {
            //             PhoneNumber = model.PhoneNumber,
            //             TemplateName = "ver_order3",
            //             BodyParameters = new List<string>()
            //             {
            //                 $"Message received, loud and clear!", $"Thank You For Registering", $"Enjoy Your Experience"

            //             }

            //         });

            var res = await _repositoryManager.Restaurant.GetRestaurant(model.RestaurantId, true);

            res.Data.WhatsappEnabled = true;

            await _repositoryManager.Restaurant.UpdateRestaurant(res.Data, true);



            var whatsappAccountToAdd = new WhatsappAccount()
            {
                RestaurantId = model.RestaurantId,
                Business_Token = get_Business_Token.Data.Business_Token,
                BusinessId = model.BusinessId,
                Client_Id = null,
                Client_Secret = null,
                PhoneNumberId = model.PhoneNumberId, 
                WabaId = model.WabaId

            };

        

            var createResult = await _repositoryManager.WhatsappAccount
                .AddWhatsappAccount(whatsappAccountToAdd, trackChanges);

            return new ServiceResponseModel<GetWhatsappAccountDto>()
            {
                Data = mapper.Map<GetWhatsappAccountDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        //Save business details after verification to send to comms api 
        public async Task<ServiceResponseModel<GetWhatsappAccountDto>> SaveDetails(AddWhatsappAccountDto model, bool trackChanges)
        {

            var res = await _repositoryManager.Restaurant.GetRestaurant(model.RestaurantId, true);

            await _repositoryManager.Restaurant.UpdateRestaurant(res.Data, true);

            var customChannelId = await _repositoryManager.CustomChannel.GetAllChannelsByRestaurant(model.RestaurantId, false);
            var nomba = customChannelId.Data.Where(x => x.Name.ToLower() == "nomba").FirstOrDefault();

            var onboard = await _whatsappService.OnboardRestaurant(new OnboardRestaurantDto()
            {
                BusinessId = model.BusinessId,
                BusinessName = res.Data.Name,
                Code = model.Code,
                PhoneNumberId = model.PhoneNumberId,
                RestaurantId = model.RestaurantId,
                SourceId = "e059a93c-5423-4d07-a7df-8e48b38c428b",
                WabaId = model.WabaId,
                CustomChannelId = nomba?.Id,
                //AppId = model.AppId

            });

            if (onboard.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetWhatsappAccountDto>()
                {
                    Message = onboard.Message,
                    Status = ResponseStatus.Failed
                };
            }
            
            res.Data.WhatsappEnabled = true;
            res.Data.BusinessId  = model.BusinessId;


            var whatsappAccountToAdd = new WhatsappAccount()
            {
                RestaurantId = model.RestaurantId,
                Business_Token = model.BusinessToken,
                BusinessId = model.BusinessId,
                Client_Id = null,
                Client_Secret = null,
                PhoneNumberId = model.PhoneNumberId,
                WabaId = model.WabaId,
                Code = model.Code

            };


            var createResult = await _repositoryManager.WhatsappAccount
                .AddWhatsappAccount(whatsappAccountToAdd, trackChanges);

            return new ServiceResponseModel<GetWhatsappAccountDto>()
            {
                Data = mapper.Map<GetWhatsappAccountDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetWhatsappAccountDto>>> GetAllWhatsappAccount()
        {
            var WhatsappAccount = await _repositoryManager.WhatsappAccount
                .GetAllWhatsappAccounts(false);

            return new ServiceResponseModel<List<GetWhatsappAccountDto>>()
            {
                Data = mapper.Map<List<GetWhatsappAccountDto>>(WhatsappAccount.Data),
                Message = WhatsappAccount.Message,
                Status = WhatsappAccount.Status
            };
        }

        public async Task<ServiceResponseModel<GetWhatsappAccountDto>> GetWhatsappAccount(string WhatsappAccountId, bool trackChanges)
        {
            var result = await _repositoryManager.WhatsappAccount.GetWhatsappAccount(WhatsappAccountId, trackChanges);

            return new ServiceResponseModel<GetWhatsappAccountDto>()
            {
                Data = mapper.Map<GetWhatsappAccountDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetWhatsappAccountDto>>> GetAllWhatsappAccountByRes(string restaurantId, string revCenterId)
        {
            var uOM = await _repositoryManager.WhatsappAccount
                .GetAllWhatsappAccountsByRestaurantId(restaurantId, revCenterId, false);

            return new ServiceResponseModel<List<GetWhatsappAccountDto>>()
            {
                Data = mapper.Map<List<GetWhatsappAccountDto>>(uOM.Data),
                Message = uOM.Message,
                Status = uOM.Status
            };
        }

        public async Task<ServiceResponseModel<GetWhatsappAccountDto>> ToggleWhatsappAccount(string WhatsappAccountId)
        {
            var checkForWhatsappAccount = await _repositoryManager.WhatsappAccount.GetWhatsappAccount(WhatsappAccountId, true);

            if (checkForWhatsappAccount.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetWhatsappAccountDto>()
                {
                    Message = "WhatsappAccount not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForWhatsappAccount.Data.IsActive = !checkForWhatsappAccount.Data.IsActive;
            var updateResult = await _repositoryManager.WhatsappAccount.UpdateWhatsappAccount(checkForWhatsappAccount.Data, true);

            return new ServiceResponseModel<GetWhatsappAccountDto>()
            {
                Data = mapper.Map<GetWhatsappAccountDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
