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
    internal class TaxRepository : RepositoryBase<Tax>, ITaxRepository
    {
        public TaxRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<Tax>> AddTax(Tax tax, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(tax);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Tax>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == tax.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Tax>()
                {
                    Message = "Failed to create Tax",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Tax>>> GetAllTax(string restaurantId, bool trackChanges)
        {
            var tax = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
               .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (tax.Count <= 0)
            {
                return new ServiceResponseModel<List<Tax>>()
                {
                    Message = "No content",
                    Data = new List<Tax>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<Tax>>()
                {
                    Status = ResponseStatus.Success,
                    Data = tax,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<Tax>> GetTax(string taxId, bool trackChanges)
        {
            var tax = await ListAll(trackChanges)
            .Include(c => c.RevenueCenters)
            .ThenInclude(c => c.RevenueCenter)
            .OrderByDescending(c => c.DateCreated)
            .FirstOrDefaultAsync(c => c.Id == taxId); //FindByCondition(c => c.Id == taxId, trackChanges);

            if (tax is null)
            {
                return new ServiceResponseModel<Tax>()
                {
                    Message = "Tax not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Tax>()
                {
                    Data = tax,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveTax(Tax tax)
        {
            if (!await Delete(tax))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Tax"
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

        public async Task<ServiceResponseModel<Tax>> UpdateTax(Tax newTax, bool trackChanges)
        {
            await Update(newTax);
            return await GetTax(newTax.Id, trackChanges);
        }
    }
}
