using Entities.DataTransferObjects;

namespace Service.Contracts
{
    public interface IWhatsappAccountService
    {
        Task<ServiceResponseModel<GetWhatsappAccountDto>> SaveDetails(AddWhatsappAccountDto model, bool trackChanges);
        Task<ServiceResponseModel<List<GetWhatsappAccountDto>>> GetAllWhatsappAccountByRes(string restaurantId, string revCenterId);
        Task<ServiceResponseModel<GetWhatsappAccountDto>> GetWhatsappAccount(string WhatsappAccountId, bool trackChanges);
        Task<ServiceResponseModel<GetWhatsappAccountDto>> AddWhatsappAccount(AddWhatsappAccountDto model, bool trackChanges);
        Task<ServiceResponseModel<GetWhatsappAccountDto>> ToggleWhatsappAccount(string WhatsappAccountId);
        //Task<ServiceResponseModel<bool>> RemoveWhatsappAccount(string WhatsappAccountId);
    }
}
