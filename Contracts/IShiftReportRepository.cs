using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IShiftReportRepository
    {
        IQueryable<ShiftReport> ListAllShiftReport (bool trackChanges);
        Task<ServiceResponseModel<List<ShiftReport>>> GetAllShiftReports(bool trackChanges);
        Task<ServiceResponseModel<List<ShiftReport>>> GetAllShiftReportsByRestaurant(DateTime? shiftStart, DateTime? shiftEnd, string restaurantId, string storeLocationId,bool trackChanges);
        Task<ServiceResponseModel<ShiftReport>> AddShiftReport(ShiftReport shiftReport, bool trackChanges);
        Task<ServiceResponseModel<List<ShiftReport>>> AddMulti(List<ShiftReport> units, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveShiftReport(ShiftReport shiftReport);
        Task<ServiceResponseModel<bool>> RemoveShiftReports(List <ShiftReport> shiftReports);
        Task<ServiceResponseModel<ShiftReport>> GetShiftReport(string shiftReportId, bool trackChanges);
        Task<ServiceResponseModel<ShiftReport>> UpdateShiftReport(ShiftReport shiftReport, bool trackChanges);
        Task<ServiceResponseModel<List<ShiftReport>>> UpdateShiftReports(List<ShiftReport> shiftReports, bool trackChanges);
    }
}
