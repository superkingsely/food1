using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.Embedly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IEmbedlyService
    {
        Task<ServiceResponseModel<CheckoutData>> CheckoutWallet(CheckOutWalletDto model);
        Task<ServiceResponseModel<List<GetBankAndCodeResponse>>> GetBankAndCode();
        Task<ServiceResponseModel<InterBankTransferResponseDto>> InterBankTransfer(InterBankTransferRequestDto model);
    }
}

