using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    public class PriceListRepository : RepositoryBase<PriceList>, IPriceListRepository
    {
        public PriceListRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<PriceList>> AddPriceList(PriceList priceList, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(priceList);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<PriceList>()
                {
                    Data = await FindByCondition(c => c.Id == priceList.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<PriceList>()
                {
                    Message = "Failed to create price list",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<PriceList> ListAllPriceList(bool trackChanges)
        {
            return ListAll(trackChanges);

        }

        public async Task<ServiceResponseModel<List<PriceList>>> GetAllPriceLists(bool trackChanges)
        {
            var priceLists = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (priceLists.Count <= 0)
            {
                return new ServiceResponseModel<List<PriceList>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<PriceList>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<PriceList>>()
                {
                    Message = "success",
                    Data = priceLists,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<PriceList>>> GetAllPriceListsByRestaurant(string restaurantId, bool trackChanges)
        {
            var PriceList = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Where(c => c.RestaurantId == restaurantId)
               //.Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (PriceList.Count <= 0)
            {
                return new ServiceResponseModel<List<PriceList>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<PriceList>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<PriceList>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = PriceList
                };
            }
        }

        public async Task<ServiceResponseModel<List<PriceList>>> GetAllSelectable(string restaurantId, bool trackChanges)
        {
            var PriceList = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.Selectable == true)
               //.Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (PriceList.Count <= 0)
            {
                return new ServiceResponseModel<List<PriceList>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<PriceList>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<PriceList>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = PriceList
                };
            }
        }

        public async Task<ServiceResponseModel<PriceList>> GetPriceList(string priceListId, bool trackChanges)
        {
            var PriceList = await ListAll(trackChanges)
               .Include(c => c.Restaurant)
               .OrderByDescending(c => c.DateCreated)
               .FirstOrDefaultAsync(c => c.Id == priceListId);

            if (PriceList is null)
            {
                return new ServiceResponseModel<PriceList>()
                {
                    Message = "price book not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<PriceList>()
                {
                    Data = PriceList,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemovePriceList(PriceList priceList)
        {
            if (!await Delete(priceList))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "failed to delete price book",
                    Data = false
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Data = true,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<PriceList>> UpdatePriceList(PriceList priceList, bool trackChanges)
        {
            await Update(priceList);
            return await GetPriceList(priceList.Id, trackChanges);
        }
    }
}
