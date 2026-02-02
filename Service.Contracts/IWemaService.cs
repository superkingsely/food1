using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.Wema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
public interface IWemaService
    {
        Task<ServiceResponseModel<InitializeWemaTransactionResponse>> InitializePayment(string key, InitializeWemaTransactionRequest model);
        Task<ServiceResponseModel<VerifyWemaTransactionResponse>> VerifyWemaTransaction(string key, string businessId, string merchantId, string transactionId);
    }
}