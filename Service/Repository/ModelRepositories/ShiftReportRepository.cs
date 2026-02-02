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
using static Entities.DatabaseModels.ShiftReport;

namespace Repository.ModelRepositories
{
    public class ShiftReportRepository : RepositoryBase<ShiftReport>, IShiftReportRepository
    {
        public ShiftReportRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<ShiftReport>> AddShiftReport(ShiftReport shiftReport, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(shiftReport);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ShiftReport>()
                {
                    Data = await FindByCondition(c => c.Id == shiftReport.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<ShiftReport>()
                {
                    Message = "Failed to create Shift Report",
                    Status = ResponseStatus.Failed
                };
            }
        }
        public async Task<ServiceResponseModel<List<ShiftReport>>> AddMulti(List<ShiftReport> units, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(units);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<List<ShiftReport>>()
                {
                    // Data = await ListAll(trackChanges)
                    // .Include(c => c.Restaurant)
                    // .Where(c => c.RestaurantId == restaurantId)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Reports Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<List<ShiftReport>>()
                {
                    Message = "Failed to create Reportss",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<ShiftReport> ListAllShiftReport (bool trackChanges)
        {
            return ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .Include(c => c.Staff)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy);
               

        }

        public async Task<ServiceResponseModel<List<ShiftReport>>> GetAllShiftReports(bool trackChanges)
        {
            var shiftReports = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .Include(c => c.Staff)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(shiftReports.Count <= 0)
            {
                return new ServiceResponseModel<List<ShiftReport>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ShiftReport>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ShiftReport>>()
                {
                    Message = "success",
                    Data = shiftReports,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<ShiftReport>>> GetAllShiftReportsByRestaurant(DateTime? shiftStart, DateTime? shiftEnd, string restaurantId, string storeLocationId, bool trackChanges)
        {
            var shiftReport = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (string.IsNullOrEmpty(storeLocationId) || c.StoreLocationId == storeLocationId))
                .Where(c => shiftStart <= c.DateCreated  && shiftEnd >= c.DateCreated)
                .Where(c => c.Status == ShiftStatus.Draft.ToString())
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .Include(c => c.Staff)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (shiftReport.Count <= 0)
            {
                return new ServiceResponseModel<List<ShiftReport>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ShiftReport>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ShiftReport>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = shiftReport
                };
            }
        }

        public async Task<ServiceResponseModel<ShiftReport>> GetShiftReport(string shiftReportId, bool trackChanges)
        {
             var shiftReport = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .Include(c => c.Staff)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == shiftReportId);

            if(shiftReport is null)
            {
                return new ServiceResponseModel<ShiftReport>()
                {
                    Message = "Shift Report not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ShiftReport>()
                {
                    Data = shiftReport,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveShiftReport(ShiftReport shiftReport)
        {
            if(!await Delete(shiftReport))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Failed to delete Shift Report",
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

        public async Task<ServiceResponseModel<ShiftReport>> UpdateShiftReport(ShiftReport shiftReport, bool trackChanges)
        {
            await Update(shiftReport);
            return await GetShiftReport(shiftReport.Id, trackChanges);
        }

        public async Task<ServiceResponseModel<bool>> RemoveShiftReports(List <ShiftReport> shiftReports)
        {
            if (!await DeleteRange(shiftReports))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete reports"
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

        public async Task<ServiceResponseModel<List<ShiftReport>>> UpdateShiftReports(List<ShiftReport> shiftReports, bool trackChanges)
        {

            var isAddedSuccessfully = await UpdateRange(shiftReports);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<List<ShiftReport>>()
                {
                    Status = ResponseStatus.Success,
                    Message = "Report Updated Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<List<ShiftReport>>()
                {
                    Message = "Failed to update Reports",
                    Status = ResponseStatus.Failed
                };
            }
        }
    }
}
