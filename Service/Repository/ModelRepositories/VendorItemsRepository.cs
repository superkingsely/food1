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
    internal class VendorItemsRepository : RepositoryBase<VendorItems>, IVendorItemsRepository
    {
        public VendorItemsRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<VendorItems>> GetVendorItemsByItem(string itemId, bool trackChanges)
        {
            var vendorItems = await ListAll(trackChanges: trackChanges)
                .Where(vi => vi.ItemId == itemId)
                .FirstOrDefaultAsync();

            if (vendorItems is null)
            {
                return new ServiceResponseModel<VendorItems>()
                {
                    Message = "VendorItems not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<VendorItems>()
                {
                    Data = vendorItems,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemoveVendorItems(List<VendorItems> vendorItems)
        {
            if (!await DeleteRange(vendorItems))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete VendorItems"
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
