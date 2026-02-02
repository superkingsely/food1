using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IWhatsappBusinessService
    {
        Task<bool> AddToWebhook(string business_token, string waba_Id, CancellationToken token);
        Task<ServiceResponseModel<GetTokenResponseDto>> GetBusinessToken(string code, CancellationToken token);
        Task<bool> RegisterPhoneNumber(string business_token, string phoneNumberId, RegisterPhoneNumber register);
       
    }
}