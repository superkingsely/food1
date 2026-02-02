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
    public class PriceBookRepository : RepositoryBase<PriceBook>, IPriceBookRepository
    {
        public PriceBookRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<PriceBook>> AddPriceBook(PriceBook priceBook, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(priceBook);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<PriceBook>()
                {
                    Data = await FindByCondition(c => c.Id == priceBook.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<PriceBook>()
                {
                    Message = "Failed to create price book",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<PriceBook> ListAllPriceBook(bool trackChanges)
        {
            return ListAll(trackChanges);

        }

        public async Task<ServiceResponseModel<List<PriceBook>>> GetAllPriceBooks(bool trackChanges)
        {
            var PriceBooks = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPrices)
                 .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                 .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                 .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                 .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (PriceBooks.Count <= 0)
            {
                return new ServiceResponseModel<List<PriceBook>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<PriceBook>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<PriceBook>>()
                {
                    Message = "success",
                    Data = PriceBooks,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<PriceBook>>> GetAllPriceBooksByRestaurant(string restaurantId, bool trackChanges)
        {
            var priceBook = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPrices)
                 .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                 .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                 .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                 .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Where(c => c.RestaurantId == restaurantId)
               //.Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (priceBook.Count <= 0)
            {
                return new ServiceResponseModel<List<PriceBook>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<PriceBook>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<PriceBook>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = priceBook
                };
            }
        }

        public async Task<ServiceResponseModel<PriceBook>> GetPriceBook(string priceBookId, bool trackChanges)
        {
            var priceBook = await ListAll(trackChanges)
               .Include(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPrices)
                 .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                 .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                 .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                 .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
               .OrderByDescending(c => c.DateCreated)
               .FirstOrDefaultAsync(c => c.Id == priceBookId);

            if (priceBook is null)
            {
                return new ServiceResponseModel<PriceBook>()
                {
                    Message = "price book not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<PriceBook>()
                {
                    Data = priceBook,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemovePriceBook(PriceBook priceBook)
        {
            if (!await Delete(priceBook))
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

        public async Task<ServiceResponseModel<PriceBook>> UpdatePriceBook(PriceBook priceBook, bool trackChanges)
        {
            await Update(priceBook);
            return await GetPriceBook(priceBook.Id, trackChanges);
        }
    }
}
