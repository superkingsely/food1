using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IPriceBookService
    {
       
        Task<ServiceResponseModel<List<GetPriceBookDto>>> GetAllPriceBooks();
        Task<ServiceResponseModel<List<GetPriceBookDto>>> GetAllPriceBooksByRestaurant(string restaurantId);

        //Task<ServiceResponseModel<List<GetPriceBookDto>>> GetAllPriceBooksByRevCenter(string revCenterId);

        Task<ServiceResponseModel<GetPriceBookDto>> GetPriceBook(string priceBookId, bool trackChanges);

        Task<ServiceResponseModel<GetPriceBookDto>> AddPriceBook(AddPriceBookDto priceBookDto, bool trackChanges);

        Task<ServiceResponseModel<GetPriceBookDto>> UpdatePriceBook(string priceBookId, UpdatePriceBookDto model);

        Task<ServiceResponseModel<GetPriceBookDto>> TogglePriceBook(string priceBookId);
    }
}
