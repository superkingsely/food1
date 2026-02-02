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
    internal class DiscountItemRepository : RepositoryBase<DiscountItem>, IDiscountItemRepository
    {
        public DiscountItemRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public IQueryable<DiscountItem> ListItems(bool trackChanges)
        {
            return ListAll(trackChanges)
            .Include(c => c.Item)
            .Include(c => c.ItemParent)
            .Include(c => c.ItemPackage)
            .Include(c => c.DiscountCode);
        }


        public async Task<ServiceResponseModel<bool>> RemoveDiscountItems(List<DiscountItem> items)
        {
            if (!await DeleteRange(items))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete Items"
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
