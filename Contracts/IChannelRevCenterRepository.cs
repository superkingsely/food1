using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IChannelRevenueCenterRepository
    {
        public IQueryable<ChannelRevenueCenter> GetChannels(bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveChannelRevenueCenters(List<ChannelRevenueCenter> sources);
        
    }
}
