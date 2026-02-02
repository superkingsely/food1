using System;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
	public interface ICustomClaimRepository
	{
       Task<ServiceResponseModel<CustomClaim>> CreateClaimAsync(CustomClaim claim);

        Task<ServiceResponseModel<CustomClaim>> UpdateClaimAsync(CustomClaim claim, bool trackChanges);

        Task<ServiceResponseModel<CustomClaim>> GetByNameOrAliasAsync(string nameOrAlias, bool trackChanges);

        Task<ServiceResponseModel<CustomClaim>> GetByNameAndAliasAsync(string name, string alias, bool trackChanges);

        Task<ServiceResponseModel<CustomClaim>> GetClaimByIdAsync(string id, bool trackChanges);

        Task<ServiceResponseModel<List<CustomClaim>>> GetAllClaimsAsync(bool trackChanges);

    }
}

