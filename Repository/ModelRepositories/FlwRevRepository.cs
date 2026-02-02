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
    public class FlwRevenueCenterRepository : RepositoryBase<FlwRevenueCenter>, IFlwRevenueCenterRepository
    {
        public FlwRevenueCenterRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }


        public async Task<ServiceResponseModel<FlwRevenueCenter>> AddFlwRevenueCenter(FlwRevenueCenter flwRevenueCenter, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(flwRevenueCenter);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<FlwRevenueCenter>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == flwRevenueCenter.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<FlwRevenueCenter>()
                {
                    Message = "Failed to create Flw RevenueCenter",
                    Status = ResponseStatus.Failed
                };
            }
        }
       

        public IQueryable<FlwRevenueCenter> ListAllFlwRevenueCenter ( bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

        public async Task<ServiceResponseModel<FlwRevenueCenter>> GetFlwRevenueCenter(string revenueCenterId, bool trackChanges)
        {
             var FlwRevenueCenter = await ListAll(trackChanges)
                .Include(c => c.RevenueCenter)
                .Include(c => c.NombaAccount)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.RevenueCenterId == revenueCenterId);

            if(FlwRevenueCenter is null)
            {
                return new ServiceResponseModel<FlwRevenueCenter>()
                {
                    Message = "Flw RevenueCenter not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<FlwRevenueCenter>()
                {
                    Data = FlwRevenueCenter,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

    }
}
