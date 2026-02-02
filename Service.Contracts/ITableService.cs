using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface ITableService
    {
        Task<ServiceResponseModel<List<GetTableDto>>> GetAllTables();

        Task<ServiceResponseModel<List<GetTableDto>>> GetAllInActiveTables(string revenueCenterId);
        Task<ServiceResponseModel<List<GetTableDto>>> GetAllTablesByRestaurant(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<List<GetTableDto>>> GetAllTablesByRevenueCenter(string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<GetTableDto>> GetTableByNumber(string revenueCenterId, int tableNumber,bool trackChanges);

        Task<ServiceResponseModel<GetTableDto>> GetTable(string tableId, bool trackChanges);

        Task<ServiceResponseModel<GetTableDto>> AddTable(AddTableDto tableDto, bool trackChanges);
        Task<ServiceResponseModel<GetTableDto>> AddMultipleTables(AddMultipleTableDto tableDto, int number, bool trackChanges);

        Task<ServiceResponseModel<GetTableDto>> UpdateTable(string tableId, UpdateTableDto model);

        Task<ServiceResponseModel<GetTableDto>> ToggleTable(string tableId);

        Task<ServiceResponseModel<GetTableDto>> ReserveTable(string tableId);

        Task<ServiceResponseModel<GetTableDto>> DeactivateTable(string tableId);
    }
}
