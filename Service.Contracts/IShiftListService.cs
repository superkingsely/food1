using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IShiftListService
    {
        Task<ServiceResponseModel<List<GetShiftListDto>>> GetAllShiftList(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetShiftListDto>>> GetAllActive(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetShiftListDto>> GetShiftList(string ShiftListId, bool trackChanges);

        Task<ServiceResponseModel<GetShiftListDto>> AddShiftList(AddShiftListDto ShiftListDto, bool trackChanges);

        Task<ServiceResponseModel<GetShiftListDto>> UpdateShiftList(string ShiftListId, UpdateShiftListDto model);

        Task<ServiceResponseModel<GetShiftListDto>> ToggleShiftList(string ShiftListId);
    }
}
