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
    internal class PurchaseCostRepository : RepositoryBase<PurchaseCost>, IPurchaseCostRepository
    {
        public PurchaseCostRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

         public async Task<ServiceResponseModel<PurchaseCost>> GetPurchaseCost(string purchaseCostId, bool trackChanges)
        {
            var item = await ListAll(trackChanges)
                .Include(c => c.PurchaseOrder)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == purchaseCostId);
                

            if (item is null)
            {
                return new ServiceResponseModel<PurchaseCost>()
                {
                    Message = "Purchse Cost not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<PurchaseCost>()
                {
                    Data = item,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemovePurchaseCosts(List<PurchaseCost> Costs)
        {
            if (!await DeleteRange(Costs))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Purchase Cost"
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
