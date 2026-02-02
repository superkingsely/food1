using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IReservationService
    {
        Task<ServiceResponseModel<List<GetReservationDto>>> GetAllReservations();
        Task<ServiceResponseModel<List<GetReservationDto>>> GetAllReservationsByRestaurant(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetReservationDto>> GetReservation(string reservationId, bool trackChanges);

        Task<ServiceResponseModel<GetReservationDto>> AddReservation(AddReservationDto reservationDto, bool trackChanges);

        Task<ServiceResponseModel<GetReservationDto>> ToggleReservation(string reservationId);
        Task<ServiceResponseModel<GetReservationDto>> UpdateReservation(string ReservationId, UpdateReservationDto model);

        Task<ServiceResponseModel<bool>> RemoveReservation(string reservationId);
    }
}
