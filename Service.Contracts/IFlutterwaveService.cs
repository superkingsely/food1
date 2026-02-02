using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.FlutterWave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
public interface IFlutterWaveService
    {
        Task<ServiceResponseModel<InitializeFlwTransactionResponse>> InitiateTransaction(InitiateFlwTransaction model, string key, CancellationToken token);
        Task<bool> VerifyFlwTransaction(string transactionReference, CancellationToken token);
    }
}