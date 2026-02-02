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
    internal class ChargeServiceRepository : RepositoryBase<ChargeService>, IChargeServiceRepository
    {
        public ChargeServiceRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }


        public async Task<ServiceResponseModel<bool>> RemoveChargeServices(List<ChargeService> services)
        {
            if (!await DeleteRange(services))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete charge services"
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
