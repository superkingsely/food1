using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IOrderTransactionRepository
    {
        Task<ServiceResponseModel<List<OrderTransaction>>> GetAllOrderTransactions(bool trackChanges);

        Task<ServiceResponseModel<OrderTransaction>> AddOrderTransaction(OrderTransaction orderTransaction, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveOrderTransaction(OrderTransaction orderTransaction);

        Task<ServiceResponseModel<OrderTransaction>> GetOrderTransaction(string orderTransactionId, bool trackChanges);
        Task<ServiceResponseModel<OrderTransaction>> GetOrderTransactionByRef(string reference, bool trackChanges);

        Task<ServiceResponseModel<OrderTransaction>> UpdateOrderTransaction(OrderTransaction newOrderTransaction, bool trackChanges);
    }
}
