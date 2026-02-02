using Entities.DataTransferObjects;

namespace Service.Contracts
{
    public interface INombaAccountService
    {
        Task<ServiceResponseModel<List<GetNombaAccountDto>>> GetAllNombaAccountByRes(string restaurantId, string revCenterId);
        Task<ServiceResponseModel<GetNombaAccountDto>> GetNombaAccount(string nombaAccountId, bool trackChanges);
        Task<ServiceResponseModel<GetNombaAccountDto>> AddNombaAccount(AddNombaAccountDto model, bool trackChanges);
        Task<ServiceResponseModel<GetNombaAccountDto>> AddRev(NombaRevDto revDto, bool trackChanges);
        Task<ServiceResponseModel<GetNombaAccountDto>> AddFlwRev(NombaRevDto revDto, bool trackChanges);
        Task<ServiceResponseModel<GetNombaAccountDto>> AddPaystackRev(NombaRevDto revDto, bool trackChanges);
        Task<ServiceResponseModel<GetNombaAccountDto>> AddEmbedlyRev(NombaRevDto revDto, bool trackChanges);
        Task<ServiceResponseModel<GetNombaAccountDto>> ToggleNombaAccount(string NombaAccountId);
        //Task<ServiceResponseModel<bool>> RemoveNombaAccount(string NombaAccountId);
    }
}
