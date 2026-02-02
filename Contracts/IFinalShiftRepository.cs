using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IFinalShiftRepository
    {
        IQueryable<FinalShift> ListAllFinalShift (bool trackChanges);
        Task<ServiceResponseModel<List<FinalShift>>> GetAllFinalShifts(bool trackChanges);
        Task<ServiceResponseModel<List<FinalShift>>> GetAllFinalShiftsByRestaurant(DateTime? shiftStart, DateTime? shiftEnd, string restaurantId, string storeLocationId, bool trackChanges);
        Task<ServiceResponseModel<List<FinalShift>>> GetAllDraft(DateTime? shiftStart, DateTime? shiftEnd, string restaurantId, string storeLocationId, bool trackChanges);
        Task<ServiceResponseModel<FinalShift>> AddFinalShift(FinalShift shifts, bool trackChanges);
        Task<ServiceResponseModel<List<FinalShift>>> AddMulti(List<FinalShift> units, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveFinalShift(FinalShift finalShift);
        Task<ServiceResponseModel<bool>> RemoveFinalShifts(List <FinalShift> finalShifts);
        Task<ServiceResponseModel<FinalShift>> GetFinalShift(string finalShiftId, bool trackChanges);
        Task<ServiceResponseModel<FinalShift>> UpdateFinalShift(FinalShift finalShift, bool trackChanges);
        Task<ServiceResponseModel<List<FinalShift>>> UpdateFinalShifts(List<FinalShift> finalShifts, bool trackChanges);
    }
}
