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
    public interface IEmbedlyPayoutService
    {
        Task<ServiceResponseModel<List<GetBankAndCodeResponse>>> GetBankAndCode();
        Task<ServiceResponseModel<InterBankTransferResponseDto>> CreateEmbedlyPayout(InterBankTransferRequestDto payoutDto, bool trackChanges);
        //Task<ServiceResponseModel<InterBankTransferResponseDto>> ClientPayout(bool trackChanges);
        Task<ServiceResponseModel<InterBankTransferResponseDto>> ClientPayoutV2(bool trackChanges);
        Task<ServiceResponseModel<InterBankTransferResponseDto>> ClientPayoutV3(bool trackChanges);
    }
}

