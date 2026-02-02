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
    internal class ChannelRevenueCenterRepository : RepositoryBase<ChannelRevenueCenter>, IChannelRevenueCenterRepository
    {
        public ChannelRevenueCenterRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public IQueryable<ChannelRevenueCenter> GetChannels(bool trackChanges)
        {
            return ListAll(trackChanges)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannel);

        }

        public async Task<ServiceResponseModel<bool>> RemoveChannelRevenueCenters(List<ChannelRevenueCenter> sources)
        {
            if (!await DeleteRange(sources))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Channel "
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

       
    }
}
