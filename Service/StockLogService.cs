using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Service.Contracts;
using System;


namespace Service
{
    public class StockLogService : IStockLogService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public StockLogService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        // public async Task<ServiceResponseModel<GetStockLogDto>> AddStockLog(CreateStockLogDto StockLogDto, bool trackChanges)
        // {
        //     var restaurant = await _repositoryManager.Restaurant.GetRestaurant(StockLogDto.RestaurantId, trackChanges);
        //     if (restaurant.Status == ResponseStatus.NotFound)
        //     {
        //         return new ServiceResponseModel<GetStockLogDto>()
        //         {
        //             Message = "Restaurant Does Not Exist",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

            
        //     var StockLogToAdd = new StockLog()
        //     {
        //         SenderLocationId = StockLogDto.SenderLocationId,
        //         DeliveryLocationId = StockLogDto.DeliveryLocationId,
        //         RestaurantId = StockLogDto.RestaurantId,
        //         SenderRestaurantId = StockLogDto.SenderRestaurantId,
        //         VendorId = StockLogDto.VendorId,
        //         RequisitionType = RequisitionTypes.Purchase.ToString()
        //     };

        //     var itemRequestsToAdd = new List<ItemRequest>();

        //     foreach (var item in StockLogDto.Items)
        //     {
        //         var items = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);
        //         if (items.Status == ResponseStatus.NotFound)
        //         {
        //             return new ServiceResponseModel<GetStockLogDto>()
        //             {
        //                 Message = "Item you are requesting Does Not Exist",
        //                 Status = ResponseStatus.NotFound
        //             };
        //         }

        //         var unitOM = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(item.UnitOfMeasurementId, trackChanges);
        //         if (unitOM.Status == ResponseStatus.NotFound)
        //         {
        //             return new ServiceResponseModel<GetStockLogDto>()
        //             {
        //                 Message = "Unit Of Measurement Does Not Exist",
        //                 Status = ResponseStatus.NotFound
        //             };
        //         }

        //         itemRequestsToAdd.Add(new ItemRequest()
        //         {
        //             ItemId = item.ItemId,
        //             Description = item.Description,
        //             UnitOfMeasurementId = item.UnitOfMeasurementId, 
        //             QuantityDesired = item.QuantityDesired, 
        //         });
        //     }

        //     StockLogToAdd.Items = itemRequestsToAdd;

        //     var createResult = await _repositoryManager.StockLog
        //         .AddStockLog(StockLogToAdd, trackChanges);

        //     return new ServiceResponseModel<GetStockLogDto>()
        //     {
        //         Data = mapper.Map<GetStockLogDto>(createResult.Data),
        //         Message = createResult.Message,
        //         Status = createResult.Status
        //     };
        // }

        public async Task<ServiceResponseModel<List<GetStockLogDto>>> GetAllStockLogsByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetStockLogDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var StockLog = await _repositoryManager.StockLog
                .GetAllStockLogsByRestaurant(restaurantId, false);

            return new ServiceResponseModel<List<GetStockLogDto>>()
            {
                Data = mapper.Map<List<GetStockLogDto>>(StockLog.Data),
                Message = StockLog.Message,
                Status = StockLog.Status
            };
        }
        

        public async Task<ServiceResponseModel<GetStockLogDto>> GetStockLog(string StockLogId, bool trackChanges)
        {
            var result = await _repositoryManager.StockLog.GetStockLog(StockLogId, trackChanges);

            return new ServiceResponseModel<GetStockLogDto>()
            {
                Data = mapper.Map<GetStockLogDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockLogDto>> ToggleStockLog(string StockLogId)
        {
            var checkForStockLog = await _repositoryManager.StockLog.GetStockLog(StockLogId, true);

            if (checkForStockLog.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockLogDto>()
                {
                    Message = "Stock Request not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForStockLog.Data.IsActive = !checkForStockLog.Data.IsActive;
            var updateResult = await _repositoryManager.StockLog.UpdateStockLog(checkForStockLog.Data, true);

            return new ServiceResponseModel<GetStockLogDto>()
            {
                Data = mapper.Map<GetStockLogDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        

       

       

    }
}
