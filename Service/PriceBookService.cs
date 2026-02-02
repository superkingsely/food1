using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class PriceBookService : IPriceBookService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public PriceBookService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetPriceBookDto>> AddPriceBook(AddPriceBookDto bookDto, bool trackChanges)
        {

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(bookDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPriceBookDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            //var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(bookDto.RevenueCenterId, trackChanges);
            //if (revenueCenter.Status == ResponseStatus.NotFound)
            //{
            //    return new ServiceResponseModel<GetPriceBookDto>()
            //    {
            //        Message = "Revenue Center Does Not Exist",
            //        Status = ResponseStatus.NotFound
            //    };
            //}

            var priceBookToAdd = new PriceBook()
            {
                Name = bookDto.Name.Trim(),
                Description = bookDto.Description.Trim(),
                RestaurantId = bookDto.RestaurantId,
            };

            var itemsToAdd = new List<PriceBookItem>();

            foreach (var item in bookDto.Items)
            {
                itemsToAdd.Add(new PriceBookItem()
                {
                    PriceBookId = priceBookToAdd.Id,
                    ItemId = item.ItemId,
                    ItemRecipeId = item.ItemRecipeId,
                    ItemPackageId = item.ItemPackageId,
                    ItemParentId = item.ItemParentId,
                });

                var pricesToAdd = new List<ItemPrice>();
                {
                    foreach (var price in bookDto.Items)
                    {

                    }
                }
            }

            var createResult = await _repositoryManager.PriceBook
                .AddPriceBook(priceBookToAdd, trackChanges);

            return new ServiceResponseModel<GetPriceBookDto>()
            {
                Data = mapper.Map<GetPriceBookDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }


        public async Task<ServiceResponseModel<List<GetPriceBookDto>>> GetAllPriceBooks()
        {
            var priceBook = await _repositoryManager.PriceBook
                .GetAllPriceBooks(false);

            return new ServiceResponseModel<List<GetPriceBookDto>>()
            {
                Data = mapper.Map<List<GetPriceBookDto>>(priceBook.Data),
                Message = priceBook.Message,
                Status = priceBook.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetPriceBookDto>>> GetAllPriceBooksByRestaurant(string restaurantId)
        {
            var priceBook = await _repositoryManager.PriceBook
                .GetAllPriceBooksByRestaurant(restaurantId, false);

            return new ServiceResponseModel<List<GetPriceBookDto>>()
            {
                Data = mapper.Map<List<GetPriceBookDto>>(priceBook.Data),
                Message = priceBook.Message,
                Status = priceBook.Status
            };
        }

        //public async Task<ServiceResponseModel<List<GetPriceBookDto>>> GetAllPriceBooksByRevCenter(string revCenterId)
        //{
        //    var PriceBook = await _repositoryManager.PriceBook
        //        .GetAllPriceBooksByRev(revCenterId, false);

        //    return new ServiceResponseModel<List<GetPriceBookDto>>()
        //    {
        //        Data = mapper.Map<List<GetPriceBookDto>>(PriceBook.Data),
        //        Message = PriceBook.Message,
        //        Status = PriceBook.Status
        //    };
        //}

        public async Task<ServiceResponseModel<GetPriceBookDto>> GetPriceBook(string priceBookId, bool trackChanges)
        {
            var result = await _repositoryManager.PriceBook.GetPriceBook(priceBookId, trackChanges);

            return new ServiceResponseModel<GetPriceBookDto>()
            {
                Data = mapper.Map<GetPriceBookDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetPriceBookDto>> TogglePriceBook(string priceBookId)
        {
            var checkForPriceBook = await _repositoryManager.PriceBook.GetPriceBook(priceBookId, true);

            if (checkForPriceBook.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPriceBookDto>()
                {
                    Message = "PriceBook not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForPriceBook.Data.IsActive = !checkForPriceBook.Data.IsActive;
            var updateResult = await _repositoryManager.PriceBook.UpdatePriceBook(checkForPriceBook.Data, true);

            return new ServiceResponseModel<GetPriceBookDto>()
            {
                Data = mapper.Map<GetPriceBookDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetPriceBookDto>> UpdatePriceBook(string priceBookId, UpdatePriceBookDto model)
        {
            var checkForPriceBook = await _repositoryManager.PriceBook.GetPriceBook(priceBookId, true);

            if (checkForPriceBook.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPriceBookDto>()
                {
                    Message = "PriceBook does not exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var updateResult = await _repositoryManager.PriceBook.UpdatePriceBook(checkForPriceBook.Data, true);


            return new ServiceResponseModel<GetPriceBookDto>()
            {
                Data = mapper.Map<GetPriceBookDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
