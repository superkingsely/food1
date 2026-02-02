using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.Bond;
//using Entities.DataTransferObjects.Integrations.Synergy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IBondService
    {
        Task<ServiceResponseModel<CreateMerchantResponseDto>> CreateMerchant(CreateMerchantDto model, CancellationToken token);
        //Task<ServiceResponseModel<BondResponseDto>> CreateCustomer(string merchantKey, CreateCustomerDto model, CancellationToken token);
        Task<CreateCustomerResponseDto> CreateCustomer(string merchantKey, CreateCustomerDto model, CancellationToken token);
        Task<BondResponseDto> AllocatePoints(AllocatePointsDto model, CancellationToken token);
     
        //Task<ServiceResponseModel<GetCustomersResponseDto>> GetCustomersByMerchant(string merchantId, CancellationToken token);
        Task<GetCustomersResponseDto> GetCustomersByMerchant(string merchantId, string phone, CancellationToken token);
        Task<ServiceResponseModel<BondResponseDto>> GetCustomerPointsBalance(CancellationToken token);
    }
}

