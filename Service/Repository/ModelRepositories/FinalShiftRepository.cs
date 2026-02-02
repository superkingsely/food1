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
    public class FinalShiftRepository : RepositoryBase<FinalShift>, IFinalShiftRepository
    {
        public FinalShiftRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<FinalShift>> AddFinalShift(FinalShift shifts, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(shifts);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<FinalShift>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == shifts.Id),
                    Status = ResponseStatus.Success,
                    Message = "Report Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<FinalShift>()
                {
                    Message = "Failed to create Report",
                    Status = ResponseStatus.Failed
                };
            }
        }


        public async Task<ServiceResponseModel<List<FinalShift>>> AddMulti(List<FinalShift> shifts, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(shifts);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<List<FinalShift>>()
                {
                    // Data = await ListAll(trackChanges)
                    // .Include(c => c.Restaurant)
                    // .Where(c => c.RestaurantId == restaurantId)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Report Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<List<FinalShift>>()
                {
                    Message = "Failed to create Report",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<FinalShift> ListAllFinalShift (bool trackChanges)
        {
            return ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation)
                .Include(c => c.Staff)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Item)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.StoreLocation)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Staff);
               

        }

        public async Task<ServiceResponseModel<List<FinalShift>>> GetAllFinalShifts(bool trackChanges)
        {
            var FinalShifts = await ListAll(trackChanges)
               .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation)
                .Include(c => c.Staff)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Item)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.StoreLocation)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Staff)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(FinalShifts.Count <= 0)
            {
                return new ServiceResponseModel<List<FinalShift>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<FinalShift>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<FinalShift>>()
                {
                    Message = "success",
                    Data = FinalShifts,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<FinalShift>>> GetAllFinalShiftsByRestaurant(DateTime? shiftStart, DateTime? shiftEnd, string restaurantId, string storeLocationId, bool trackChanges)
        {
            var FinalShift = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (string.IsNullOrEmpty(storeLocationId) || c.StoreLocationId == storeLocationId))
                .Where(c => shiftStart <= c.DateCreated  && shiftEnd >= c.DateCreated)
                .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation)
                .Include(c => c.Staff)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Item)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.StoreLocation)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Staff)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (FinalShift.Count <= 0)
            {
                return new ServiceResponseModel<List<FinalShift>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<FinalShift>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<FinalShift>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = FinalShift
                };
            }
        }

        public async Task<ServiceResponseModel<List<FinalShift>>> GetAllDraft(DateTime? shiftStart, DateTime? shiftEnd, string restaurantId, string storeLocationId, bool trackChanges)
        {
            var FinalShift = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (string.IsNullOrEmpty(storeLocationId) || c.StoreLocationId == storeLocationId))
                .Where(c => shiftStart <= c.DateCreated  && shiftEnd >= c.DateCreated)
                .Where(c => c.Status == ShiftStatus.Draft.ToString())
                .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation)
                .Include(c => c.Staff)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Item)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.StoreLocation)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Staff)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (FinalShift.Count <= 0)
            {
                return new ServiceResponseModel<List<FinalShift>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<FinalShift>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<FinalShift>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = FinalShift
                };
            }
        }

        public async Task<ServiceResponseModel<FinalShift>> GetFinalShift(string finalShiftId, bool trackChanges)
        {
             var FinalShift = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.StoreLocation)
                .Include(c => c.Staff)
                .Include(c => c.ApprovedBy)
                .Include(c => c.RejectedBy)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Item)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.StoreLocation)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.ShiftReports)
                .ThenInclude(c => c.Staff)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == finalShiftId);

            if(FinalShift is null)
            {
                return new ServiceResponseModel<FinalShift>()
                {
                    Message = "Shift Report not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<FinalShift>()
                {
                    Data = FinalShift,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveFinalShift(FinalShift finalShift)
        {
            if(!await Delete(finalShift))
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

        public async Task<ServiceResponseModel<FinalShift>> UpdateFinalShift(FinalShift finalShift, bool trackChanges)
        {
            await Update(finalShift);
            return await GetFinalShift(finalShift.Id, trackChanges);
        }

        public async Task<ServiceResponseModel<bool>> RemoveFinalShifts(List <FinalShift> finalShifts)
        {
            if (!await DeleteRange(finalShifts))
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

        public async Task<ServiceResponseModel<List<FinalShift>>> UpdateFinalShifts(List<FinalShift> finalShifts, bool trackChanges)
        {

            var isAddedSuccessfully = await UpdateRange(finalShifts);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<List<FinalShift>>()
                {
                    Status = ResponseStatus.Success,
                    Message = "Report Updated Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<List<FinalShift>>()
                {
                    Message = "Failed to update Reports",
                    Status = ResponseStatus.Failed
                };
            }
        }
    }
}
