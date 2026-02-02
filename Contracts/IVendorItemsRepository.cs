using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IVendorItemsRepository
    {
        //Task<ServiceResponseModel<VendorItems>> GetVendorItems(string VendorItemsId, bool trackChanges);'
        Task<ServiceResponseModel<VendorItems>> GetVendorItemsByItem(string itemId, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveVendorItems(List<VendorItems> vendorItems);
        
    }
}
