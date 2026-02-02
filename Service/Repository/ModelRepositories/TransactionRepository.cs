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
    internal class OrderTransactionRepository : RepositoryBase<OrderTransaction>, IOrderTransactionRepository
    {
        public OrderTransactionRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<OrderTransaction>> AddOrderTransaction(OrderTransaction orderTransaction, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(orderTransaction);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<OrderTransaction>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == orderTransaction.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<OrderTransaction>()
                {
                    Message = "Failed to create OrderTransaction",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<OrderTransaction>>> GetAllOrderTransactions(bool trackChanges)
        {
            var OrderTransaction = await ListAll(trackChanges)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (OrderTransaction.Count <= 0)
            {
                return new ServiceResponseModel<List<OrderTransaction>>()
                {
                    Message = "No content",
                    Data = new List<OrderTransaction>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<OrderTransaction>>()
                {
                    Status = ResponseStatus.Success,
                    Data = OrderTransaction,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<OrderTransaction>> GetOrderTransaction(string orderTransactionId, bool trackChanges)
        {
            var orderTransaction = await ListAll(trackChanges)
                  .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == orderTransactionId);//FindByCondition(c => c.Id == orderTransactionId, trackChanges);

            if (orderTransaction is null)
            {
                return new ServiceResponseModel<OrderTransaction>()
                {
                    Message = "Order Transaction not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<OrderTransaction>()
                {
                    Data = orderTransaction,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<OrderTransaction>> GetOrderTransactionByRef(string reference, bool trackChanges)
        {
            var orderTransaction = await ListAll(trackChanges)
                  .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.ReferenceNumber == reference);//FindByCondition(c => c.Id == orderTransactionId, trackChanges);

            if (orderTransaction is null)
            {
                return new ServiceResponseModel<OrderTransaction>()
                {
                    Message = "Order Transaction not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<OrderTransaction>()
                {
                    Data = orderTransaction,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveOrderTransaction(OrderTransaction orderTransaction)
        {
            if (!await Delete(orderTransaction))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete transaction"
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

        public async Task<ServiceResponseModel<OrderTransaction>> UpdateOrderTransaction(OrderTransaction newOrderTransaction, bool trackChanges)
        {
            await Update(newOrderTransaction);
            return await GetOrderTransaction(newOrderTransaction.Id, trackChanges);
        }
    }
}
