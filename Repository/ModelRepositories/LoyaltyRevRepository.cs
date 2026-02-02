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
    internal class LoyaltyRevRepository : RepositoryBase<LoyaltyRev>, ILoyaltyRevRepository
    {
        public LoyaltyRevRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public IQueryable<LoyaltyRev> ListLoyalty(bool trackChanges)
        {
            return ListAll(trackChanges);
        }

        public async Task<ServiceResponseModel<bool>> RemoveLoyaltyRevs(List<LoyaltyRev> sources)
        {
            if (!await DeleteRange(sources))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Revenue Centers"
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
