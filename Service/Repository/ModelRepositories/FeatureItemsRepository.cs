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
    internal class FeatureItemsRepository : RepositoryBase<FeatureItems>, IFeatureItemsRepository
    {
        public FeatureItemsRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<List<FeatureItems>>> GetAllFeatureItems(string restaurantId, bool trackChanges)
        {
            var FeatureItemss = await ListAll(trackChanges)
                .Where(c => c.Item.RestaurantId == restaurantId)
                .Include(c => c.Item.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(FeatureItemss.Count <= 0)
            {
                return new ServiceResponseModel<List<FeatureItems>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<FeatureItems>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<FeatureItems>>()
                {
                    Message = "success",
                    Data = FeatureItemss,
                    Status = ResponseStatus.Success
                };
            }
        }

        


        public async Task<ServiceResponseModel<bool>> RemoveFeatureItemss(List<FeatureItems> sources)
        {
            if (!await DeleteRange(sources))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Source"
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
