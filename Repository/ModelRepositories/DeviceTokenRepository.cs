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
    internal class DeviceTokenRepository : RepositoryBase<DeviceToken>, IDeviceTokenRepository
    {
        public DeviceTokenRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<DeviceToken>> AddTokens(List<DeviceToken> deviceToken)
        {
            var isAddedSuccessfully = await AddRangeAsync(deviceToken);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<DeviceToken>()
                {
                    //Data = await FindByCondition(c => c.Id == deviceToken.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<DeviceToken>()
                {
                    Message = "Failed to add tokens",
                    Status = ResponseStatus.Failed
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemoveDeviceTokens(List<DeviceToken> sources)
        {
            if (!await DeleteRange(sources))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete"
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
