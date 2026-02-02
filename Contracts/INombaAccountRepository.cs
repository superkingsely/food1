using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface INombaAccountRepository
    {
        IQueryable<NombaAccount> ListAllNombaAccount ( bool trackChanges);
        Task<ServiceResponseModel<List<NombaAccount>>> GetAllNombaAccounts(bool trackChanges);
        Task<ServiceResponseModel<List<NombaAccount>>> GetAllNombaAccountsByRestaurantId(string restaurantId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<NombaAccount>> GetNombaAccountByRes(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<NombaAccount>> AddNombaAccount(NombaAccount nombaAccount, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveNombaAccount(NombaAccount nombaAccount);

        Task<ServiceResponseModel<NombaAccount>> GetNombaAccount(string nombaAccountId, bool trackChanges);

        Task<ServiceResponseModel<NombaAccount>> UpdateNombaAccount(NombaAccount newNombaAccount, bool trackChanges);
    }
}
