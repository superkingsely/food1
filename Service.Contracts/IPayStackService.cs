using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.PayStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IPayStackService
    {
        Task<ServiceResponseModel<PaymentResponse>> InitializePayment(string accountId, PaymentRequest model);
        Task<bool> VerifyTransaction(string accountId, string transactionReference, CancellationToken token);
        Task<ServiceResponseModel<AssignResponse>> AssignDVA(string authToken, AssignDVA model);
        Task<ServiceResponseModel<PaystackCustomerResponse>> FetchCustomer(string email);
        Task<ServiceResponseModel<GetSplitCodeDto>> SplitCode(string authToken, SplitCode model);
        Task<bool> OldVerifyTransaction(string transactionReference, CancellationToken token);
    }
}

