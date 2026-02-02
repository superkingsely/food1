using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IOrderPaymentChannelService
    {
        Task<ServiceResponseModel<List<GetOrderPaymentChannelDto>>> GetAllOrderPaymentChannel();

        Task<ServiceResponseModel<GetOrderPaymentChannelDto>> GetOrderPaymentChannel(string orderPaymentChannelId, bool trackChanges);

        //Task<ServiceResponseModel<GetOrderPaymentChannelDto>> AddOrderPaymentChannel(AddOrderPaymentChannelDto orderPaymentChannelDto, bool trackChanges);

        Task<ServiceResponseModel<GetOrderPaymentChannelDto>> ToggleOrderPaymentChannel(string orderPaymentChannelId);
    }
}
