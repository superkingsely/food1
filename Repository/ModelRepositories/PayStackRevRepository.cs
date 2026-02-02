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
    public class PayStackRevCenterRepository : RepositoryBase<PayStackRevCenter>, IPayStackRevCenterRepository
    {
        public PayStackRevCenterRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }


        public async Task<ServiceResponseModel<PayStackRevCenter>> AddPayStackRevCenter(PayStackRevCenter payStackRevCenter, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(payStackRevCenter);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<PayStackRevCenter>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == payStackRevCenter.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<PayStackRevCenter>()
                {
                    Message = "Failed to create PayStack RevenueCenter",
                    Status = ResponseStatus.Failed
                };
            }
        }
       

        public IQueryable<PayStackRevCenter> ListAllPayStackRevCenter ( bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

        public async Task<ServiceResponseModel<PayStackRevCenter>> GetPayStackRevCenter(string revenueCenterId, bool trackChanges)
        {
             var payStackRevCenter = await ListAll(trackChanges)
                .Include(c => c.RevenueCenter)
                .Include(c => c.NombaAccount)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.RevenueCenterId == revenueCenterId);

            if(payStackRevCenter is null)
            {
                return new ServiceResponseModel<PayStackRevCenter>()
                {
                    Message = "PayStack RevenueCenter not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<PayStackRevCenter>()
                {
                    Data = payStackRevCenter,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

    }
}
