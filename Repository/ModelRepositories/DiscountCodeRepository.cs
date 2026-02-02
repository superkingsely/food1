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
    public class DiscountCodeRepository : RepositoryBase<DiscountCode>, IDiscountCodeRepository
    {
        public DiscountCodeRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<DiscountCode>> AddDiscountCode(DiscountCode discountCode, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(discountCode);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<DiscountCode>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == discountCode.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<DiscountCode>()
                {
                    Message = "Failed to create DiscountCode",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<DiscountCode>>> GetAllDiscountCodes(bool trackChanges)
        {
            var discountCodes = await ListAll(trackChanges)
                .Include(c => c.CreatedBy)
                .Include( c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (discountCodes.Count <= 0)
            {
                return new ServiceResponseModel<List<DiscountCode>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<DiscountCode>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<DiscountCode>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = discountCodes
                };
            }
        }

        public async Task<ServiceResponseModel<List<DiscountCode>>> GetAllDiscountCodesByRes(DateFilter model, string restaurantId,bool trackChanges)
        {
            var discountCodes = await ListAll(trackChanges)
                .Include(c => c.CreatedBy)
                .Include( c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (discountCodes.Count <= 0)
            {
                return new ServiceResponseModel<List<DiscountCode>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<DiscountCode>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<DiscountCode>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = discountCodes
                };
            }
        }

        public async Task<ServiceResponseModel<List<DiscountCode>>> GetAllUnExpired(string restaurantId,bool trackChanges)
        {
            var discountCodes = await ListAll(trackChanges)
                .Include(c => c.CreatedBy)
                .Include( c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.ExpiryDate >= DateTime.UtcNow)
                .Where(c => c.ItemDiscount == false)
                //.Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (discountCodes.Count <= 0)
            {
                return new ServiceResponseModel<List<DiscountCode>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<DiscountCode>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<DiscountCode>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = discountCodes
                };
            }
        }


        public async Task<ServiceResponseModel<DiscountCode>> GetDiscountCode(string discountCodeId, bool trackChanges)
        {
            var discountCode = await FindByCondition(c => c.Id == discountCodeId, trackChanges);

            if (discountCode is null)
            {
                return new ServiceResponseModel<DiscountCode>()
                {
                    Message = "DiscountCode not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<DiscountCode>()
                {
                    Data = discountCode,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<DiscountCode>> CheckValidityByCode(string code, string restaurantId, bool trackChanges)
        {
            //var discountCode = await FindByCondition(c => c.Code == code && c.RestaurantId == restaurantId, trackChanges);
            var discountCode = await ListAll(trackChanges)
                .Include(c => c.CreatedBy)
                .Include( c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .FirstOrDefaultAsync(c => c.RestaurantId == restaurantId && c.Code == code);
                

            if (discountCode is null)
            {
                return new ServiceResponseModel<DiscountCode>()
                {
                    Message = "DiscountCode not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<DiscountCode>()
                {
                    Data = discountCode,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<DiscountCode>> GetDiscountCodeByCode(string code, bool trackChanges)
        {
            var discountCode =  await ListAll(trackChanges)
                .Include(c => c.CreatedBy)
                .Include( c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .FirstOrDefaultAsync(c => c.Code == code); //await FindByCondition(c => c.Code == code, trackChanges);

            if (discountCode is null)
            {
                return new ServiceResponseModel<DiscountCode>()
                {
                    Message = "DiscountCode not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<DiscountCode>()
                {
                    Data = discountCode,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemoveDiscountCode(DiscountCode discountCode)
        {
            if (!await Delete(discountCode))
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

        public async Task<ServiceResponseModel<DiscountCode>> UpdateDiscountCode(DiscountCode newDiscountCode, bool trackChanges)
        {
            await Update(newDiscountCode);
            return await GetDiscountCode(newDiscountCode.Id, trackChanges);
        }

    }
}
