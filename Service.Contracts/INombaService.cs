using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.Nomba;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
public interface INombaService
    {
        Task<ServiceResponseModel<InitializeNombaTransactionResponse>> InitializePayment(string accountId, string clientId, string token, InitializeNombaTransactionRequest request);
        Task<ServiceResponseModel<NombaToken>> GetNombaToken(string accountId, string clientId, string secret);
        Task<ServiceResponseModel<NombaSubAccounts>> GetSubAccounts(string accountId, CancellationToken token = default);
        //Task<ServiceResponseModel<NombaSubAccountResponse>> GetNombaSubAccounts(CancellationToken token);
        //Task<NombaSubAccountResponse> GetNombaSubAccounts(CancellationToken token);
        Task<bool> VerifyNombaTransaction(string accountId, string clientId, string secret, NombaTransactionRequest model);
    }
}