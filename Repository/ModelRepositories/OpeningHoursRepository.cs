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
    internal class OpeningHoursRepository : RepositoryBase<OpeningHours>, IOpeningHoursRepository
    {
        public OpeningHoursRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }      

        public async Task<ServiceResponseModel<bool>> RemoveOpeningHours(List<OpeningHours> hours)
        {
            if (!await DeleteRange(hours))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Opening Hours"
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
