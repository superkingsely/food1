using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    internal class OrderPaymentChannelRepository : RepositoryBase<OrderPaymentChannel>, IOrderPaymentChannelRepository
    {
        public OrderPaymentChannelRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<OrderPaymentChannel>> AddOrderPaymentChannel(OrderPaymentChannel orderPaymentChannel, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(orderPaymentChannel);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<OrderPaymentChannel>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == orderPaymentChannel.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<OrderPaymentChannel>()
                {
                    Message = "Failed to create OrderPaymentChannel",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<OrderPaymentChannel> ListAllChannels(bool trackChanges)
        {
            return ListAll(trackChanges)
            .Include(c => c.Restaurant)
            .Include(c => c.Order)
            .ThenInclude(c => c.CreatedBy);
        }

        public async Task<ServiceResponseModel<List<OrderPaymentChannel>>> GetAllOrderPaymentChannel(bool trackChanges)
        {
            var orderPaymentChannel = await ListAll(trackChanges)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orderPaymentChannel.Count <= 0)
            {
                return new ServiceResponseModel<List<OrderPaymentChannel>>()
                {
                    Message = "No content",
                    Data = new List<OrderPaymentChannel>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<OrderPaymentChannel>>()
                {
                    Status = ResponseStatus.Success,
                    Data = orderPaymentChannel,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<OrderPaymentChannel>> GetOrderPaymentChannel(string orderPaymentChannelId, bool trackChanges)
        {
            var orderPaymentChannel = await FindByCondition(c => c.Id == orderPaymentChannelId, trackChanges);

            if (orderPaymentChannel is null)
            {
                return new ServiceResponseModel<OrderPaymentChannel>()
                {
                    Message = "OrderPaymentChannel not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<OrderPaymentChannel>()
                {
                    Data = orderPaymentChannel,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveOrderPaymentChannel(OrderPaymentChannel orderPaymentChannel)
        {
            if (!await Delete(orderPaymentChannel))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to Delete OrderPaymentChannel"
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Message = "success",
                    Data = true
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveOrderPaymentChannels(List<OrderPaymentChannel> channels)
        {
            if (!await DeleteRange(channels))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Payment Channels"
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Message = "success",
                    Data = true
                };
            }


        }

        public async Task<ServiceResponseModel<OrderPaymentChannel>> UpdateOrderPaymentChannel(OrderPaymentChannel newOrderPaymentChannel, bool trackChanges)
        {
            await Update(newOrderPaymentChannel);
            return await GetOrderPaymentChannel(newOrderPaymentChannel.Id, trackChanges);
        }
    }
}
