using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class TableService : ITableService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public TableService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetTableDto>> AddTable(AddTableDto tableDto, bool trackChanges)
        {
            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(tableDto.RevenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTableDto>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingTable = await _repositoryManager.Table.GetTableByNumber(tableDto.TableNumber, tableDto.RevenueCenterId, trackChanges);
            if (existingTable.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetTableDto>()
                {
                    Message = "Table Number is Taken",
                    Status = ResponseStatus.NotFound
                };
            }

            var tableToAdd = new Table()
            {
                //Name = tableDto.Name.Trim(),
                TableNumber = tableDto.TableNumber,
                RevenueCenterId = tableDto.RevenueCenterId,
                TableStatus = TableStatus.InActive,
                NumberOfGuests = tableDto.NumberOfGuests

            };

            var createResult = await _repositoryManager.Table
                .AddTable(tableToAdd, trackChanges);

            return new ServiceResponseModel<GetTableDto>()
            {
                Data = mapper.Map<GetTableDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetTableDto>> AddMultipleTables(AddMultipleTableDto tableDto, int number, bool trackChanges)
        {
            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(tableDto.RevenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTableDto>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // var existingTable = await _repositoryManager.Table.GetTableByNumber(tableDto.TableNumber, tableDto.RevenueCenterId, trackChanges);
            // if (existingTable.Status == ResponseStatus.Success)
            // {
            //     return new ServiceResponseModel<GetTableDto>()
            //     {
            //         Message = "Table Number is Taken",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            if(number <= 0 || number >= 50)
            {
               return new ServiceResponseModel<GetTableDto>()
                {
                    Message = "Number of Tables Cannot Be Less Than 0 Or Greater Than 50",
                    Status = ResponseStatus.NotFound
                };
            }

            int minumumcount = 0;
            int maximumcount = 0;

            var lastCount = await _repositoryManager.Table.GetTableCount(tableDto.RevenueCenterId, false);

            minumumcount += lastCount.Data; 
            maximumcount = number + minumumcount;
            int tablenumber = 1;

            var tablesToAdd = new List<Table>();

            for(var i = minumumcount; i < maximumcount; i++)
            { 
                tablesToAdd.Add(new Table()
                {
                    Name = "Table" + (lastCount.Data + tablenumber).ToString(),
                    TableNumber = lastCount.Data + tablenumber,
                    RevenueCenterId = tableDto.RevenueCenterId,
                    TableStatus = TableStatus.InActive,
                    NumberOfGuests = tableDto.NumberOfGuests

                });

                tablenumber += 1;

            }

            var createResult = await _repositoryManager.Table
                .AddMultipleTables(tablesToAdd, trackChanges);

            return new ServiceResponseModel<GetTableDto>()
            {
                Data = mapper.Map<GetTableDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetTableDto>>> GetAllTables()
        {
            var tables = await _repositoryManager.Table
                .GetAllTables(false);

            return new ServiceResponseModel<List<GetTableDto>>()
            {
                Data = mapper.Map<List<GetTableDto>>(tables.Data),
                Message = tables.Message,
                Status = tables.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetTableDto>>> GetAllTablesByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetTableDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var tables = await _repositoryManager.Table
                .GetAllTablesByRestaurant(restaurantId, false);

            return new ServiceResponseModel<List<GetTableDto>>()
            {
                Data = mapper.Map<List<GetTableDto>>(tables.Data),
                Message = tables.Message,
                Status = tables.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetTableDto>>> GetAllTablesByRevenueCenter(string revenueCenterId, bool trackChanges)
        {
            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetTableDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var tables = await _repositoryManager.Table
                .GetAllTablesByRevenueCenter(revenueCenterId, false);

            return new ServiceResponseModel<List<GetTableDto>>()
            {
                Data = mapper.Map<List<GetTableDto>>(tables.Data),
                Message = tables.Message,
                Status = tables.Status
            };
        }

        public async Task<ServiceResponseModel<GetTableDto>> GetTableByNumber(string revenueCenterId, int tableNumber,bool trackChanges)
        {
            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <GetTableDto>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var tables = await _repositoryManager.Table
                .GetTableByNumber(tableNumber,revenueCenterId, false);

            return new ServiceResponseModel<GetTableDto>()
            {
                Data = mapper.Map<GetTableDto>(tables.Data),
                Message = tables.Message,
                Status = tables.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetTableDto>>> GetAllInActiveTables(string revenueCenterId)
        {
            var tables = await _repositoryManager.Table
                .GetAllInActiveTables(revenueCenterId, false);

            return new ServiceResponseModel<List<GetTableDto>>()
            {
                Data = mapper.Map<List<GetTableDto>>(tables.Data),
                Message = tables.Message,
                Status = tables.Status
            };
        }

        public async Task<ServiceResponseModel<GetTableDto>> GetTable(string TableId, bool trackChanges)
        {
            var result = await _repositoryManager.Table.GetTable(TableId, trackChanges);

            return new ServiceResponseModel<GetTableDto>()
            {
                Data = mapper.Map<GetTableDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetTableDto>> ToggleTable(string tableId)
        {
            var checkForTable = await _repositoryManager.Table.GetTable(tableId, true);

            if (checkForTable.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTableDto>()
                {
                    Message = "Table not found",
                    Status = ResponseStatus.NotFound
                };
            }

            //checkForTable.Data.TableStatus = TableStatus.InActive;
            checkForTable.Data.IsActive = !checkForTable.Data.IsActive;
            var updateResult = await _repositoryManager.Table.UpdateTable(checkForTable.Data, true);

            return new ServiceResponseModel<GetTableDto>()
            {
                Data = mapper.Map<GetTableDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetTableDto>> ReserveTable(string tableId)
        {
            var checkForTable = await _repositoryManager.Table.GetTable(tableId, true);

            if (checkForTable.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTableDto>()
                {
                    Message = "Table not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForTable.Data.TableStatus = TableStatus.Reserved;
            var updateResult = await _repositoryManager.Table.UpdateTable(checkForTable.Data, true);

            return new ServiceResponseModel<GetTableDto>()
            {
                Data = mapper.Map<GetTableDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetTableDto>> DeactivateTable(string tableId)
        {
            var checkForTable = await _repositoryManager.Table.GetTable(tableId, true);

            if (checkForTable.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTableDto>()
                {
                    Message = "Table not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForTable.Data.TableStatus = TableStatus.InActive;
            var updateResult = await _repositoryManager.Table.UpdateTable(checkForTable.Data, true);

            return new ServiceResponseModel<GetTableDto>()
            {
                Data = mapper.Map<GetTableDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetTableDto>> UpdateTable(string tableId, UpdateTableDto model)
        {
            var checkForTable = await _repositoryManager.Table.GetTable(tableId, true);

            if (checkForTable.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTableDto>()
                {
                    Message = "Table does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForTable.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForTable.Data.Name : model.Name;
            checkForTable.Data.NumberOfGuests = String.IsNullOrEmpty(model.NumberOfGuests.ToString())?  checkForTable.Data.NumberOfGuests : model.NumberOfGuests;

            var updateResult = await _repositoryManager.Table.UpdateTable(checkForTable.Data, true);


            return new ServiceResponseModel<GetTableDto>()
            {
                Data = mapper.Map<GetTableDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
