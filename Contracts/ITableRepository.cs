using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface ITableRepository
    {
        Task<ServiceResponseModel<List<Table>>> GetAllTables(bool trackChanges);

        Task<ServiceResponseModel<List<Table>>> GetAllInActiveTables(string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<Table>>> GetAllTablesByRestaurant(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<List<Table>>> GetAllTablesByRevenueCenter(string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<int>> GetTableCount(string revenueCenterId, bool trackChanges);

        Task<ServiceResponseModel<Table>> AddTable(Table table, bool trackChanges);
        Task<ServiceResponseModel<Table>> AddMultipleTables(List<Table> tables, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveTable(Table table);

        Task<ServiceResponseModel<Table>> GetTable(string tableId, bool trackChanges);
        Task<ServiceResponseModel<Table>> GetTableNumber(int tableNumber, bool trackChanges);

        Task<ServiceResponseModel<Table>> GetTableByNumber(int tableNumber, string revenueCenterId, bool trackChanges);

        Task<ServiceResponseModel<Table>> UpdateTable(Table newTable, bool trackChanges);
    }
}
