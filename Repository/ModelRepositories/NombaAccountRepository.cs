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
    public class NombaAccountRepository : RepositoryBase<NombaAccount>, INombaAccountRepository
    {
        public NombaAccountRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<NombaAccount>> AddNombaAccount(NombaAccount nombaAccount, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(nombaAccount);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<NombaAccount>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == nombaAccount.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<NombaAccount>()
                {
                    Message = "Failed to create Nomba Account",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<NombaAccount> ListAllNombaAccount ( bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

        public async Task<ServiceResponseModel<List<NombaAccount>>> GetAllNombaAccounts(bool trackChanges)
        {
            var  nombaAccounts=  await ListAll(trackChanges)
            .Include(c => c.Restaurant)
            .Include(c => c.RevenueCenters)
            .ThenInclude(c => c.RevenueCenter)
            .Include(c => c.FlwRevenueCenters)
            .Include(c => c.PayStackRevCenters)
            .Include(c => c.EmbedlyRevCenters)
            .Include(c => c.WemaRevCenters)
            .ThenInclude(c => c.RevenueCenter)
                
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(nombaAccounts.Count <= 0)
            {
                return new ServiceResponseModel<List<NombaAccount>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<NombaAccount>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<NombaAccount>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = nombaAccounts
                };
            } 
        }

        public async Task<ServiceResponseModel<List<NombaAccount>>> GetAllNombaAccountsByRestaurantId(string restaurantId, string revCenterId,  bool trackChanges)
        {
            var nombaAccounts = await ListAll(trackChanges)
               .Include(c => c.Restaurant)
               .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.FlwRevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.PayStackRevCenters)
                .Include(c => c.EmbedlyRevCenters)
                .Include(c => c.WemaRevCenters)
                .Where(c => c.RestaurantId == restaurantId )
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (nombaAccounts.Count <= 0)
            {
                return new ServiceResponseModel<List<NombaAccount>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<NombaAccount>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<NombaAccount>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = nombaAccounts
                };
            }
        }
        
        public async Task<ServiceResponseModel<NombaAccount>> GetNombaAccountByRes(string restaurantId, bool trackChanges)
        {
             var nombaAccount = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.FlwRevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.PayStackRevCenters)
                .Include(c => c.EmbedlyRevCenters)
                .Include(c => c.WemaRevCenters)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.RestaurantId == restaurantId);

            if(nombaAccount is null)
            {
                return new ServiceResponseModel<NombaAccount>()
                {
                    Message = "NombaAccount not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<NombaAccount>()
                {
                    Data = nombaAccount,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<NombaAccount>> GetNombaAccount(string nombaAccountId, bool trackChanges)
        {
            var nombaAccount = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.FlwRevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.PayStackRevCenters)
                .Include(c => c.EmbedlyRevCenters)
                .Include(c => c.WemaRevCenters)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == nombaAccountId);

            if (nombaAccount is null)
            {
                return new ServiceResponseModel<NombaAccount>()
                {
                    Message = "NombaAccount not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<NombaAccount>()
                {
                    Data = nombaAccount,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveNombaAccount(NombaAccount NombaAccount)
        {
            if(!await Delete(NombaAccount))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete"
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

        public async Task<ServiceResponseModel<NombaAccount>> UpdateNombaAccount(NombaAccount newNombaAccount, bool trackChanges)
        {
            await Update(newNombaAccount);
            return await GetNombaAccount(newNombaAccount.Id, trackChanges);
        }
    }
}
