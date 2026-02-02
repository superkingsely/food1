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
    public interface IWhatsappAccountRepository
    {
        IQueryable<WhatsappAccount> ListAllWhatsappAccount (bool trackChanges);
        Task<ServiceResponseModel<List<WhatsappAccount>>> GetAllWhatsappAccounts(bool trackChanges);
        Task<ServiceResponseModel<List<WhatsappAccount>>> GetAllWhatsappAccountsByRestaurantId(string restaurantId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<WhatsappAccount>> GetWhatsappAccountByRes(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<WhatsappAccount>> AddWhatsappAccount(WhatsappAccount whatsappAccount, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveWhatsappAccount(WhatsappAccount whatsappAccount);

        Task<ServiceResponseModel<WhatsappAccount>> GetWhatsappAccount(string whatsappAccountId, bool trackChanges);

        Task<ServiceResponseModel<WhatsappAccount>> UpdateWhatsappAccount(WhatsappAccount newWhatsappAccount, bool trackChanges);
    }
}
