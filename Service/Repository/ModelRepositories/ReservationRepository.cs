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
    public class ReservationRepository : RepositoryBase<Reservation>, IReservationRepository
    {
        public ReservationRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<Reservation>> AddReservation(Reservation reservation, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(reservation);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Reservation>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == reservation.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Reservation>()
                {
                    Message = "Failed to create Reservation",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Reservation>>> GetAllReservations(bool trackChanges)
        {
            var Reservations = await ListAll(trackChanges)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (Reservations.Count <= 0)
            {
                return new ServiceResponseModel<List<Reservation>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Reservation>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Reservation>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = Reservations
                };
            }
        }

        public async Task<ServiceResponseModel<List<Reservation>>> GetAllReservationsByDate(int tableNumber, DateTime startDate, bool trackChanges)
        {
            var reservations = await ListAll(trackChanges)
                .Where(c => c.TableNumber == tableNumber )
                .Where(c => c.StartDate == startDate)
                .OrderByDescending(c => c.StartDate)
                .ToListAsync();

            if (reservations.Count <= 0)
            {
                return new ServiceResponseModel<List<Reservation>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Reservation>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Reservation>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = reservations
                };
            }
        }

        public async Task<ServiceResponseModel<List<Reservation>>> GetAllReservationsByRestaurant(string restaurantId, bool trackChanges)
        {
            var reservations = await ListAll(trackChanges)
                .Where(c => c.Table.RevenueCenter.RestaurantId == restaurantId)
                .Include(c => c.Table)
                .ThenInclude(C => C.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (reservations.Count <= 0)
            {
                return new ServiceResponseModel<List<Reservation>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Reservation>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Reservation>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = reservations
                };
            }
        }


        public async Task<ServiceResponseModel<Reservation>> GetReservation(string reservationId, bool trackChanges)
        {
            var reservation = await FindByCondition(c => c.Id == reservationId, trackChanges);

            if (reservation is null)
            {
                return new ServiceResponseModel<Reservation>()
                {
                    Message = "Reservation not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Reservation>()
                {
                    Data = reservation,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<Reservation>> GetReservationByTableNumber(int TableNumber, bool trackChanges)
        {
            var reservation = await FindByCondition(c => c.TableNumber == TableNumber, trackChanges);

            if (reservation is null)
            {
                return new ServiceResponseModel<Reservation>()
                {
                    Message = "Reservation not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Reservation>()
                {
                    Data = reservation,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveReservation(Reservation reservation)
        {
            if (!await Delete(reservation))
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

        public async Task<ServiceResponseModel<Reservation>> UpdateReservation(Reservation newReservation, bool trackChanges)
        {
            await Update(newReservation);
            return await GetReservation(newReservation.Id, trackChanges);
        }
    }
}
