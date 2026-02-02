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
    public class EmbedlyRevCenterRepository : RepositoryBase<EmbedlyRevCenter>, IEmbedlyRevCenterRepository
    {
        public EmbedlyRevCenterRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }


        public async Task<ServiceResponseModel<EmbedlyRevCenter>> AddEmbedlyRevCenter(EmbedlyRevCenter embedlyRevCenter, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(embedlyRevCenter);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<EmbedlyRevCenter>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == embedlyRevCenter.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<EmbedlyRevCenter>()
                {
                    Message = "Failed to create Embedly RevenueCenter",
                    Status = ResponseStatus.Failed
                };
            }
        }
       

        public IQueryable<EmbedlyRevCenter> ListAllEmbedlyRevCenter ( bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

        public async Task<ServiceResponseModel<EmbedlyRevCenter>> GetEmbedlyRevCenter(string revenueCenterId, bool trackChanges)
        {
             var embedlyRevCenter = await ListAll(trackChanges)
                .Include(c => c.RevenueCenter)
                .Include(c => c.NombaAccount)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.RevenueCenterId == revenueCenterId);

            if(embedlyRevCenter is null)
            {
                return new ServiceResponseModel<EmbedlyRevCenter>()
                {
                    Message = "Embedly Revenue Center not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<EmbedlyRevCenter>()
                {
                    Data = embedlyRevCenter,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

    }
}
