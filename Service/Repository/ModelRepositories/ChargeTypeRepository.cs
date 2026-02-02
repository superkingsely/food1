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
    internal class ChargeTypeRepository : RepositoryBase<ChargeType>, IChargeTypeRepository
    {
        public ChargeTypeRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<ChargeType>> AddChargeType(ChargeType chargeType, bool trackChanges)
        {
            var isAddSuccessfully = await Create(chargeType);

            if (isAddSuccessfully)
            {
                return new ServiceResponseModel<ChargeType>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == chargeType.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ChargeType>()
                {
                    Message = "Failed to create charge type",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<ChargeType>>> GetAllChargeTypes(bool trackChanges)
        {
            var chargeTypes = await ListAll(trackChanges)
                .Include( c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(chargeTypes.Count <= 0)
            {
                return new ServiceResponseModel<List<ChargeType>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ChargeType>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ChargeType>>()
                {
                    Data = chargeTypes,
                    Status = ResponseStatus.Success,
                    Message = "Success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ChargeType>>> GetAllchargeTypesByRestaurant(string restaurantId, bool trackChanges)
        {
            var chargeTypes = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId )
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (chargeTypes.Count <= 0)
            {
                return new ServiceResponseModel<List<ChargeType>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ChargeType>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ChargeType>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = chargeTypes
                };
            }
        }

        public async Task<ServiceResponseModel<ChargeType>> GetChargeType(string chargeTypeId, bool trackChanges)
        {
            var chargeType = await FindByCondition(c => c.Id == chargeTypeId, trackChanges);

            if(chargeType is null)
            {
                return new ServiceResponseModel<ChargeType>()
                {
                    Message = "Charge type not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ChargeType>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = chargeType
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveChargeType(ChargeType chargeType)
        {
            if(!await Delete(chargeType))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Failed to delete",
                    Data = false
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Data = true,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<ChargeType>> UpdateChargeType(ChargeType chargeType, bool trackChanges)
        {
            await Update(chargeType);
            return await GetChargeType(chargeType.Id, trackChanges);
        }
    }
}
