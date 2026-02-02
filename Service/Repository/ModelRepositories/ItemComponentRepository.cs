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
    internal class ItemComponentRepository : RepositoryBase<ItemComponent>, IItemComponentRepository
    {
        public ItemComponentRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }


        public async Task<ServiceResponseModel<bool>> RemoveItemComponents(List<ItemComponent> components)
        {
            if (!await DeleteRange(components))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Components"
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
