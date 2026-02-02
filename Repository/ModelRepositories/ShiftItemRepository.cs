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
    internal class ShiftItemRepository : RepositoryBase<ShiftItem>, IShiftItemRepository
    {
        public ShiftItemRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }


        public async Task<ServiceResponseModel<bool>> RemoveShiftItems(List<ShiftItem> items)
        {
            if (!await DeleteRange(items))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete "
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
