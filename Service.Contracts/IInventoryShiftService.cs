using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IInventoryShiftService
    {
        Task<ServiceResponseModel<List<FinalShiftReportDto>>> InventoryShiftReport(GenShiftFilter model, string restaurantId, string staffId, string revenueCenterId,  bool trackChanges);
        Task<ServiceResponseModel<List<FinalShiftReportDto>>> NewShiftReport(GenShiftFilter model, string restaurantId, string revenueCenterId, string staffId, bool trackChanges);
        Task<ServiceResponseModel<List<FinalShiftReportDto>>> GetAllShiftReports(ShiftFilter model, string restaurantId, string revenueCenterId);
        Task<ServiceResponseModel<FinalShiftReportDto>> GetShiftReport(string shiftReportId, bool trackChanges);
        Task<ServiceResponseModel<FinalShiftReportDto>> UpdateShiftReport(string shiftReportId, List<UpdateInventoryShiftDto> shiftReports);
        Task<ServiceResponseModel<FinalShiftReportDto>> AddItemToReport(string shiftReportId, List<AddInventoryShiftDto> model);
        Task<ServiceResponseModel<FinalShiftReportDto>> ApproveShiftReport(ApproveShiftReportDto model);
        Task<ServiceResponseModel<FinalShiftReportDto>> RejectShiftReport(RejectShiftReportDto model);
        Task<ServiceResponseModel<FinalShiftReportDto>> DraftShiftReport(string shiftReportId, List<AddInventoryShiftDto > shiftReports);
        //Task<ServiceResponseModel<FinalShiftReportDto>> DraftShiftReport(string shiftReportId, List<UpdateInventoryShiftDto> shiftReports);

        Task<ServiceResponseModel<List<CheckUOM>>> CheckUOM(string restaurantId, string revCenterId,bool trackChanges);
    }
}
