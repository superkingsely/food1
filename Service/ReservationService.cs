using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ReservationService : IReservationService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public ReservationService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetReservationDto>> AddReservation(AddReservationDto reservationDto, bool trackChanges)
        {
            //var table = await _repositoryManager.Table.GetTableByNumber(reservationDto.TableNumber, trackChanges);
            //if (table.Status == ResponseStatus.NotFound)
            //{
            //    return new ServiceResponseModel<GetReservationDto>()
            //    {
            //        Message = "Table Does Not Exist",
            //        Status = ResponseStatus.NotFound
            //    };
            //}

            var reservations = await _repositoryManager.Reservation.GetAllReservationsByDate(reservationDto.TableNumber, reservationDto.StartDate, trackChanges);
            if (reservations.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetReservationDto>()
                {
                    Message = "Table With Reservation For This Time Already Exists",
                    Status = ResponseStatus.Failed
                };
            }

            var reservationToAdd = new Reservation()
            {
                CustomerName = reservationDto.CustomerName.Trim(),
                TableNumber = reservationDto.TableNumber,
                TableId = reservationDto.TableId,
                CustomerPhoneNumber = reservationDto.CustomerPhoneNumber,
                NumberOfGuests = reservationDto.NumberOfGuests,
                StartDate = reservationDto.StartDate,
                EndDate = reservationDto.EndDate,
                DownPayment = reservationDto.DownPayment

            };

            var createResult = await _repositoryManager.Reservation
                .AddReservation(reservationToAdd, trackChanges);

            return new ServiceResponseModel<GetReservationDto>()
            {
                Data = mapper.Map<GetReservationDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetReservationDto>>> GetAllReservations()
        {
            var reservations = await _repositoryManager.Reservation
                .GetAllReservations(false);

            return new ServiceResponseModel<List<GetReservationDto>>()
            {
                Data = mapper.Map<List<GetReservationDto>>(reservations.Data),
                Message = reservations.Message,
                Status = reservations.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetReservationDto>>> GetAllReservationsByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetReservationDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var reservations = await _repositoryManager.Reservation
                .GetAllReservationsByRestaurant(restaurantId, false);

            return new ServiceResponseModel<List<GetReservationDto>>()
            {
                Data = mapper.Map<List<GetReservationDto>>(reservations.Data),
                Message = reservations.Message,
                Status = reservations.Status
            };
        }


        public async Task<ServiceResponseModel<GetReservationDto>> GetReservation(string reservationId, bool trackChanges)
        {
            var result = await _repositoryManager.Reservation.GetReservation(reservationId, trackChanges);

            return new ServiceResponseModel<GetReservationDto>()
            {
                Data = mapper.Map<GetReservationDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetReservationDto>> ToggleReservation(string ReservationId)
        {
            var checkForReservation = await _repositoryManager.Reservation.GetReservation(ReservationId, true);

            if (checkForReservation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetReservationDto>()
                {
                    Message = "Reservation not found",
                    Status = ResponseStatus.NotFound
                };
            }

            //checkForReservation.Data.ReservationStatus = ReservationStatus.InActive;
            checkForReservation.Data.IsActive = !checkForReservation.Data.IsActive;
            var updateResult = await _repositoryManager.Reservation.UpdateReservation(checkForReservation.Data, true);

            return new ServiceResponseModel<GetReservationDto>()
            {
                Data = mapper.Map<GetReservationDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetReservationDto>> UpdateReservation(string ReservationId, UpdateReservationDto model)
        {
            var checkForReservation = await _repositoryManager.Reservation.GetReservation(ReservationId, true);

            if (checkForReservation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetReservationDto>()
                {
                    Message = "Reservation does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForReservation.Data.TableNumber =  model.TableNumber;
            checkForReservation.Data.NumberOfGuests = model.NumberOfGuests;
            checkForReservation.Data.CustomerName = model.CustomerName;
            checkForReservation.Data.CustomerPhoneNumber = model.CustomerPhoneNumber;
            checkForReservation.Data.StartDate = model.StartDate;
            checkForReservation.Data.EndDate = model.EndDate;

            var updateResult = await _repositoryManager.Reservation.UpdateReservation(checkForReservation.Data, true);


            return new ServiceResponseModel<GetReservationDto>()
            {
                Data = mapper.Map<GetReservationDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<bool>> RemoveReservation(string reservationId)
        {
            var checkForReservation = await _repositoryManager.Reservation.GetReservation(reservationId, true);

            if (checkForReservation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Reservation not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var deleteResult = await _repositoryManager.Reservation.RemoveReservation(checkForReservation.Data);

            var table = await _repositoryManager.Table.GetTable(checkForReservation.Data.TableId, true);
                table.Data.TableStatus = TableStatus.InActive;
                
                var updateTable = await _repositoryManager.Table.UpdateTable(table.Data, true);

            return new ServiceResponseModel<bool>()
            {
                Data = deleteResult.Data,
                Message = deleteResult.Message,
                Status = deleteResult.Status
            };
        }
    }
}
