using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IChargeOrderRepository
    {
        IQueryable<ChargeOrder> ListAllCharges(bool trackChanges);
    }
}
