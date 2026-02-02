using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    public class WemaRevCenterRepository : RepositoryBase<WemaRevCenter>, IWemaRevCenterRepository
    {
        public WemaRevCenterRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<WemaRevCenter>> AddWemaRevCenter(WemaRevCenter wemaRevCenter, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(wemaRevCenter);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<WemaRevCenter>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == wemaRevCenter.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<WemaRevCenter>()
                {
                    Message = "Failed to create Wema RevenueCenter",
                    Status = ResponseStatus.Failed
                };
            }
        }
       

        public IQueryable<WemaRevCenter> ListAllWemaRevCenter ( bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

        public async Task<ServiceResponseModel<WemaRevCenter>> GetWemaRevCenter(string revenueCenterId, bool trackChanges)
        {
             var wemaRevCenter = await ListAll(trackChanges)
                .Include(c => c.RevenueCenter)
                .Include(c => c.NombaAccount)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.RevenueCenterId == revenueCenterId);

            if(wemaRevCenter is null)
            {
                return new ServiceResponseModel<WemaRevCenter>()
                {
                    Message = "Wema RevenueCenter not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<WemaRevCenter>()
                {
                    Data = wemaRevCenter,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

    }
}
