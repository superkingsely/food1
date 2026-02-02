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
    internal class ChargeRevenueCenterRepository : RepositoryBase<ChargeRevenueCenter>, IChargeRevenueCenterRepository
    {
        public ChargeRevenueCenterRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }


        public async Task<ServiceResponseModel<bool>> RemoveChargeRevenueCenters(List<ChargeRevenueCenter> revCenters)
        {
            if (!await DeleteRange(revCenters))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete charge rev centers"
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
