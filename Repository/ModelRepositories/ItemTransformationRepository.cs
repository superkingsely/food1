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
    internal class ItemTransformationRepository : RepositoryBase<ItemTransformation>, IItemTransformationRepository
    {
        public ItemTransformationRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }


        public async Task<ServiceResponseModel<bool>> RemoveItemTransformations(List<ItemTransformation> components)
        {
            if (!await DeleteRange(components))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Items"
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
