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
    public class TableRepository : RepositoryBase<Table>, ITableRepository
    {
        public TableRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<Table>> AddTable(Table table, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(table);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Table>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == table.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Table>()
                {
                    Message = "Failed to create Table",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<Table>> AddMultipleTables(List<Table> tables, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(tables);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Table>()
                {
                    // Data = await ListAll(trackChanges)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Tables Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<Table>()
                {
                    Message = "Failed to create Table",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Table>>> GetAllTables(bool trackChanges)
        {
            var tables = await ListAll(trackChanges)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (tables.Count <= 0)
            {
                return new ServiceResponseModel<List<Table>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Table>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Table>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = tables
                };
            }
        }

        public async Task<ServiceResponseModel<List<Table>>> GetAllTablesByRestaurant(string restaurantId, bool trackChanges)
        {
            var tables = await ListAll(trackChanges)
                .Where(c => c.RevenueCenter.RestaurantId == restaurantId )
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (tables.Count <= 0)
            {
                return new ServiceResponseModel<List<Table>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Table>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Table>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = tables
                };
            }
        }

        public async Task<ServiceResponseModel<List<Table>>> GetAllTablesByRevenueCenter(string revenueCenterId, bool trackChanges)
        {
            var tables = await ListAll(trackChanges)
                .Where(c => c.RevenueCenterId == revenueCenterId )
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (tables.Count <= 0)
            {
                return new ServiceResponseModel<List<Table>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Table>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Table>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = tables
                };
            }
        }

        public async Task<ServiceResponseModel<int>> GetTableCount(string revenueCenterId, bool trackChanges)
        {
            var tables = await ListAll(trackChanges)
                .Where(c => c.RevenueCenterId == revenueCenterId )
                .OrderByDescending(c => c.DateCreated)
                .CountAsync();

            if (tables <= 0)
            {
                return new ServiceResponseModel<int>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    //Data = new List<Table>()
                };
            }
            else
            {
                return new ServiceResponseModel<int>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = tables
                };
            }
        }

        public async Task<ServiceResponseModel<List<Table>>> GetAllInActiveTables(string revenueCenterId, bool trackChanges)
        {
            var tables = await ListAll(trackChanges)
                .Where(c => c.TableStatus == TableStatus.InActive)
                .Where(c => c.RevenueCenterId == revenueCenterId)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (tables.Count <= 0)
            {
                return new ServiceResponseModel<List<Table>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Table>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Table>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = tables
                };
            }
        }

        public async Task<ServiceResponseModel<Table>> GetTable(string tableId, bool trackChanges)
        {
            var table = await FindByCondition(c => c.Id == tableId, trackChanges);

            if (table is null)
            {
                return new ServiceResponseModel<Table>()
                {
                    Message = "Table not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Table>()
                {
                    Data = table,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<Table>> GetTableByNumber(int tableNumber, string revenueCenterId, bool trackChanges)
        {
            var table = await FindByCondition(c => c.TableNumber == tableNumber && c.RevenueCenterId == revenueCenterId, trackChanges);

            if (table is null)
            {
                return new ServiceResponseModel<Table>()
                {
                    Message = "Table not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Table>()
                {
                    Data = table,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

         public async Task<ServiceResponseModel<Table>> GetTableNumber(int tableNumber, bool trackChanges)
        {
            var table = await FindByCondition(c => c.TableNumber == tableNumber, trackChanges);

            if (table is null)
            {
                return new ServiceResponseModel<Table>()
                {
                    Message = "Table not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Table>()
                {
                    Data = table,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveTable(Table table)
        {
            if (!await Delete(table))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete"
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

        public async Task<ServiceResponseModel<Table>> UpdateTable(Table newTable, bool trackChanges)
        {
            await Update(newTable);
            return await GetTable(newTable.Id, trackChanges);
        }
    }
}
