using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IPackageItemRepository
    {
        Task<ServiceResponseModel<bool>> RemovePackageItems(List <PackageItem> PackageItems);

    }
}