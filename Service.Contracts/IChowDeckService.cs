using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.ChowDeck;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IChowdeckService
    {
        Task<ServiceResponseModel<CreateDeliveryResponseDto>> CreateDelivery(CreateDeliveryDto item);
        Task<ServiceResponseModel<GetDeliveryFeeDto>> GetDeliveryFee(GetDeliveryFee item);
    }
}