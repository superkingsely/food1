using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IPriceBookRepository
    {
        IQueryable<PriceBook> ListAllPriceBook(bool trackChanges);
        Task<ServiceResponseModel<List<PriceBook>>> GetAllPriceBooks(bool trackChanges);
        Task<ServiceResponseModel<List<PriceBook>>> GetAllPriceBooksByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<PriceBook>> AddPriceBook(PriceBook priceBook, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemovePriceBook(PriceBook priceBook);

        Task<ServiceResponseModel<PriceBook>> GetPriceBook(string priceBookId, bool trackChanges);

        Task<ServiceResponseModel<PriceBook>> UpdatePriceBook(PriceBook priceBook, bool trackChanges);
    }
}
