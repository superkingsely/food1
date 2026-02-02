using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IReservationRepository
    {
        Task<ServiceResponseModel<List<Reservation>>> GetAllReservations(bool trackChanges);

        //Task<ServiceResponseModel<List<Reservation>>> GetAllActiveReservations(bool trackChanges);

        Task<ServiceResponseModel<Reservation>> AddReservation(Reservation reservation, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveReservation(Reservation reservation);

        Task<ServiceResponseModel<Reservation>> GetReservation(string reservationId, bool trackChanges);
        Task<ServiceResponseModel<Reservation>> GetReservationByTableNumber(int TableNumber, bool trackChanges);
        Task<ServiceResponseModel<List<Reservation>>> GetAllReservationsByRestaurant(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<List<Reservation>>> GetAllReservationsByDate(int tableNumber, DateTime reservationDate, bool trackChanges);

        Task<ServiceResponseModel<Reservation>> UpdateReservation(Reservation newReservation, bool trackChanges);
    }
}
