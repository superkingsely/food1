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
    public class WhatsappAccountRepository : RepositoryBase<WhatsappAccount>, IWhatsappAccountRepository
    {
        public WhatsappAccountRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<WhatsappAccount>> AddWhatsappAccount(WhatsappAccount whatsappAccount, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(whatsappAccount);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<WhatsappAccount>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == whatsappAccount.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<WhatsappAccount>()
                {
                    Message = "Failed to create Whatsapp Account",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<WhatsappAccount> ListAllWhatsappAccount ( bool trackChanges)
        {
            return ListAll(trackChanges);

        }

        public async Task<ServiceResponseModel<List<WhatsappAccount>>> GetAllWhatsappAccounts(bool trackChanges)
        {
            var  whatsappAccounts=  await ListAll(trackChanges)
            .Include(c => c.Restaurant)
                
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(whatsappAccounts.Count <= 0)
            {
                return new ServiceResponseModel<List<WhatsappAccount>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<WhatsappAccount>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<WhatsappAccount>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = whatsappAccounts
                };
            } 
        }

        public async Task<ServiceResponseModel<List<WhatsappAccount>>> GetAllWhatsappAccountsByRestaurantId(string restaurantId, string revCenterId,  bool trackChanges)
        {
            var whatsappAccounts = await ListAll(trackChanges)
               .Include(c => c.Restaurant)
                .Where(c => c.RestaurantId == restaurantId)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (whatsappAccounts.Count <= 0)
            {
                return new ServiceResponseModel<List<WhatsappAccount>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<WhatsappAccount>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<WhatsappAccount>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = whatsappAccounts
                };
            }
        }
        
        public async Task<ServiceResponseModel<WhatsappAccount>> GetWhatsappAccountByRes(string restaurantId, bool trackChanges)
        {
             var WhatsappAccount = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.RestaurantId == restaurantId);

            if(WhatsappAccount is null)
            {
                return new ServiceResponseModel<WhatsappAccount>()
                {
                    Message = "WhatsappAccount not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<WhatsappAccount>()
                {
                    Data = WhatsappAccount,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<WhatsappAccount>> GetWhatsappAccount(string WhatsappAccountId, bool trackChanges)
        {
            var whatsappAccount = await ListAll(trackChanges)
               .Include(c => c.Restaurant)
               .OrderByDescending(c => c.DateCreated)
               .FirstOrDefaultAsync(c => c.Id == WhatsappAccountId);

            if (whatsappAccount is null)
            {
                return new ServiceResponseModel<WhatsappAccount>()
                {
                    Message = "WhatsappAccount not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<WhatsappAccount>()
                {
                    Data = whatsappAccount,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveWhatsappAccount(WhatsappAccount whatsappAccount)
        {
            if(!await Delete(whatsappAccount))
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

        public async Task<ServiceResponseModel<WhatsappAccount>> UpdateWhatsappAccount(WhatsappAccount newWhatsappAccount, bool trackChanges)
        {
            await Update(newWhatsappAccount);
            return await GetWhatsappAccount(newWhatsappAccount.Id, trackChanges);
        }
    }
}
