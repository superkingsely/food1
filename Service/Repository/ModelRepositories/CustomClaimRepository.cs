using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    internal class CustomClaimRepository : RepositoryBase<CustomClaim>, ICustomClaimRepository
    {
        public CustomClaimRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<CustomClaim>> CreateClaimAsync(CustomClaim claim)
        {
            var isCreatedSuccessfully = await Create(claim);

            if (isCreatedSuccessfully)
            {
                return new ServiceResponseModel<CustomClaim>()
                {
                    Data = await GetByIDPrivate(claim.Id, true),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<CustomClaim>()
                {
                    Message = "Failed to create Claim",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<CustomClaim>>> GetAllClaimsAsync( bool trackChanges)
        {
            var data = await ListAll(trackChanges)
            .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            // var count = await ListAll(false)
            //     .CountAsync();

            // var pagedList = new PagedList<CustomClaim>(data, count,
            //     parameters.PageNumber, parameters.PageSize);

            if (data.Count > 0)
            {
                return new ServiceResponseModel<List<CustomClaim>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = data,
                    //MetaData = pagedList.MetaData
                };
            }
            else
            {
                return new ServiceResponseModel<List<CustomClaim>>()
                {
                    Data = new PagedList<CustomClaim>(),
                    Message = "No content",
                    Status = ResponseStatus.NoContent
                };
            }
        }

        public async Task<ServiceResponseModel<CustomClaim>> GetByNameAndAliasAsync(string name, string alias, bool trackChanges)
        {
            var trimmedName = name.Trim().ToLower();
            var trimmedAlias = alias.Trim().ToLower();

            var getResult = await ListAll(trackChanges)
                .FirstOrDefaultAsync(c => c.Name == trimmedName || c.Alias == trimmedAlias);

            if (getResult is null)
            {
                return new ServiceResponseModel<CustomClaim>()
                {
                    Message = "Not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<CustomClaim>()
                {
                    Message = "Success",
                    Status = ResponseStatus.Success,
                    Data = getResult
                };
            }
        }

        public async Task<ServiceResponseModel<CustomClaim>> GetByNameOrAliasAsync(string nameOrAlias, bool trackChanges)
        {
            var trimmedQuery = nameOrAlias.Trim().ToLower();

            var getResult = await ListAll(trackChanges)
                .FirstOrDefaultAsync(c => c.Name.ToLower() == trimmedQuery || c.Name.ToLower() ==  nameOrAlias);

            if(getResult is null)
            {
                return new ServiceResponseModel<CustomClaim>()
                {
                    Message = "Not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<CustomClaim>()
                {
                    Message = "Success",
                    Status = ResponseStatus.Success,
                    Data = getResult
                };
            }
        }

        public async Task<ServiceResponseModel<CustomClaim>> GetClaimByIdAsync(string id, bool trackChanges)
        {
            var data = await GetByIDPrivate(id, trackChanges);

            if (data is null)
            {
                return new ServiceResponseModel<CustomClaim>()
                {
                    Message = "Not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<CustomClaim>()
                {
                    Message = "Success",
                    Status = ResponseStatus.Success,
                    Data = data
                };
            }
        }

        // public async Task<ServiceResponseModel<CustomClaim>> GetClaimByUUIDAsync(string uuid, bool trackChanges)
        // {
        //     var data = await GetByUUIDPrivate(uuid, trackChanges);

        //     if (data is null)
        //     {
        //         return new ServiceResponseModel<CustomClaim>()
        //         {
        //             Message = "Not found",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }
        //     else
        //     {
        //         return new ServiceResponseModel<CustomClaim>()
        //         {
        //             Message = "Success.",
        //             Status = ResponseStatus.Success,
        //             Data = data
        //         };
        //     }
        // }

        public async Task<ServiceResponseModel<CustomClaim>> UpdateClaimAsync(CustomClaim claim, bool trackChanges)
        {
            await Update(claim);

            return await GetClaimByIdAsync(claim.Id, trackChanges);
        }

        private async Task<CustomClaim> GetByIDPrivate(string id, bool trackChanges)
        {
            return await ListAll(trackChanges)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // private async Task<CustomClaim> GetByUUIDPrivate(string uuid, bool trackChanges)
        // {
        //     return await ListAll(trackChanges)
        //         .FirstOrDefaultAsync(c => c.UUID == uuid);
        // }


       
    }
}
