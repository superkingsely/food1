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
    public class NombaRevenueCenterRepository : RepositoryBase<NombaRevenueCenter>, INombaRevenueCenterRepository
    {
        public NombaRevenueCenterRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }


        public async Task<ServiceResponseModel<NombaRevenueCenter>> AddNombaRevenueCenter(NombaRevenueCenter nombaRevenueCenter, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(nombaRevenueCenter);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<NombaRevenueCenter>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == nombaRevenueCenter.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<NombaRevenueCenter>()
                {
                    Message = "Failed to create NombaRevenueCenter",
                    Status = ResponseStatus.Failed
                };
            }
        }
       

        public IQueryable<NombaRevenueCenter> ListAllNombaRevenueCenter ( bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

        public async Task<ServiceResponseModel<NombaRevenueCenter>> GetNombaRevenueCenter(string revenueCenterId, bool trackChanges)
        {
             var NombaRevenueCenter = await ListAll(trackChanges)
                .Include(c => c.RevenueCenter)
                .Include(c => c.NombaAccount)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.RevenueCenterId == revenueCenterId);

            if(NombaRevenueCenter is null)
            {
                return new ServiceResponseModel<NombaRevenueCenter>()
                {
                    Message = "Nomba RevenueCenter not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<NombaRevenueCenter>()
                {
                    Data = NombaRevenueCenter,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

    }
}
