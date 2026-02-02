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
    internal class ChargeOrderRepository : RepositoryBase<ChargeOrder>, IChargeOrderRepository
    {
        public ChargeOrderRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public IQueryable<ChargeOrder> ListAllCharges(bool trackChanges)
        {
            return ListAll(trackChanges)
            .Include(c => c.ChargeType)
            .Include(c => c.Order)
            .ThenInclude(c => c.CreatedBy);
        }



    }
}
