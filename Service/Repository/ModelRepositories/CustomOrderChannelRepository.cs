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
    internal class CustomOrderChannelRepository : RepositoryBase<CustomOrderChannel>, ICustomOrderChannelRepository
    {
        public CustomOrderChannelRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public IQueryable<CustomOrderChannel> ListAllChannels(bool trackChanges)
        {
            return ListAll(trackChanges)
            .Include(c => c.CustomChannel)
            .Include(c => c.Order)
            .ThenInclude(c => c.CreatedBy);
        }



    }
}
