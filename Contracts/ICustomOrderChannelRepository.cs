using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface ICustomOrderChannelRepository
    {
        IQueryable<CustomOrderChannel> ListAllChannels(bool trackChanges);
    }
}
