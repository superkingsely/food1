using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Hangfire;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class SessionService : ISessionService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        public SessionService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetSessionDto>> AddSession(AddSessionDto model, bool trackChanges)
        {

            var sessionToAdd = new Session()
            {
                UserId = model.UserId,
                RestaurantId = model.RestaurantId,
                RevenueCenterId = model.RevenueCenterId,
                Status = SessionStatus.Open.ToString(),
                
            };

            var createResult = await _repositoryManager.Session
                .AddSession(sessionToAdd, trackChanges);

            return new ServiceResponseModel<GetSessionDto>()
            {
               
                Data = mapper.Map<GetSessionDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetSessionDto>>> GetAllSessions()
        {
            var Sessions = await _repositoryManager.Session
                .GetAllSessions(false);

            return new ServiceResponseModel<List<GetSessionDto>>()
            {
    
                Data = mapper.Map<List<GetSessionDto>>(Sessions.Data),
                Message = Sessions.Message,
                Status = Sessions.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetSessionDto>>> GetAllSessionsByRestaurant(DateFilter model, string restaurantId, string revCenterId, string status, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetSessionDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var sessions = await _repositoryManager.Session
                .GetAllSessionsByRestaurantId(model, restaurantId, revCenterId, status, false);

            return new ServiceResponseModel<List<GetSessionDto>>()
            {
                Data = mapper.Map<List<GetSessionDto>>(sessions.Data),
                Message = sessions.Message,
                Status = sessions.Status
            };
        }

        public async Task<ServiceResponseModel<GetSessionDto>> GetSession(string SessionId, bool trackChanges)
        {
            var result = await _repositoryManager.Session.GetSession(SessionId, trackChanges);

            return new ServiceResponseModel<GetSessionDto>()
            {
               
                Data = mapper.Map<GetSessionDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetSessionDto>> SessionUpdate(CloseSessionDto model, string userId, string sessionStatus, bool trackChanges)
        {
            var existingSession = await _repositoryManager.Session.GetSession(model.SessionId, true);
            if(existingSession.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetSessionDto>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Session Not Found"
                };
            }

            if (existingSession.Data.Status == SessionStatus.Closed.ToString())
            {
                return new ServiceResponseModel<GetSessionDto>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Session already closed"
                };
            }

            //var restaurant = await _repositoryManager.Restaurant.GetRestaurant(model.RestaurantId, trackChanges);

            decimal ExpectedCash = 0;
            decimal ExpectedCard = 0;
            decimal ExpectedTransfer = 0;
            decimal ExpectedChowDeck = 0;
            decimal ExpectedThirdParty = 0;

            var transactions = _repositoryManager.Order.OrderSessions(model.RestaurantId, false)
            //.Where(c => c.IsPaid == true)
            .Where(c => c.SessionId == model.SessionId && c.HasRefunds == false );

            if (transactions.Any()) 
            {
                foreach (var transaction in transactions)
                {
                    foreach (var channel in transaction.Transaction.TransactionChannels)
                    { 
                        if (channel.Channel == Channel.Cash.ToString())
                            {
                                ExpectedCash += channel.AmountPaid;
                            }

                        if (channel.Channel == Channel.Card.ToString())
                            {
                                ExpectedCard += channel.AmountPaid;
                            }

                        if (channel.Channel == Channel.Transfer.ToString())
                            {
                                ExpectedTransfer += channel.AmountPaid;
                            }
                        
                        if (channel.Channel == Channel.ChowDeck.ToString())
                            {
                                ExpectedChowDeck += channel.AmountPaid;
                            }
                        
                        if (channel.Channel == Channel.ThirdParty.ToString())
                            {
                                ExpectedThirdParty += channel.AmountPaid;
                            }



                    }
                }
            }

            existingSession.Data.ActualCard = model.ActualCard;
            existingSession.Data.ActualCash = model.ActualCash;
            existingSession.Data.ActualTransfer = model.ActualTransfer;
            existingSession.Data.ActualChowDeck = model.ActualChowDeck;
            existingSession.Data.ActualThirdParty = model.ActualThirdParty;

            //Get Expected Values
            existingSession.Data.ExpectedCard = ExpectedCard;
            existingSession.Data.ExpectedCash = ExpectedCash;
            existingSession.Data.ExpectedTransfer = ExpectedTransfer;
            existingSession.Data.ExpectedChowDeck = ExpectedChowDeck;
            existingSession.Data.ExpectedThirdParty = ExpectedThirdParty;
            //Get Variance
            existingSession.Data.CardVariance = existingSession.Data.ActualCard - ExpectedCard;
            existingSession.Data.CashVariance = existingSession.Data.ActualCash - ExpectedCash;
            existingSession.Data.TransferVariance = existingSession.Data.ActualTransfer - ExpectedTransfer;
            existingSession.Data.ChowDeckVariance = existingSession.Data.ActualChowDeck - ExpectedChowDeck;
            existingSession.Data.ThirdPartyVariance = existingSession.Data.ActualThirdParty - ExpectedThirdParty;

            var totalAmount = ExpectedCard + ExpectedCash + ExpectedTransfer + ExpectedChowDeck + ExpectedThirdParty;
            existingSession.Data.Change = totalAmount - transactions.Sum(c => c.TotalAmount);

            //Update other values
            existingSession.Data.Status = sessionStatus;
            if(sessionStatus == SessionStatus.Closed.ToString())
            {
                existingSession.Data.ClosedById = userId;
                existingSession.Data.DateTimeClosed = DateTime.UtcNow;
            }

            var result = await _repositoryManager.Session.UpdateSession(existingSession.Data, true);
           
                return new ServiceResponseModel<GetSessionDto>()
                {
                    Data = mapper.Map<GetSessionDto>(result.Data),
                    Message = result.Message,
                    Status = result.Status
                };
            
        }

        public async Task<ServiceResponseModel<GetSessionDto>> ResolveSession(string sessionId, string restaurantId, bool trackChanges)
        {
            var existingSession = await _repositoryManager.Session.GetSession(sessionId, true);
            if(existingSession.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetSessionDto>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Session Not Found"
                };
            }

            // if (existingSession.Data.Status == SessionStatus.Closed.ToString())
            // {
            //     return new ServiceResponseModel<GetSessionDto>()
            //     {
            //         Status = ResponseStatus.Failed,
            //         Message = "Session already closed"
            //     };
            // }

            decimal ExpectedCash = 0;
            decimal ExpectedCard = 0;
            decimal ExpectedTransfer = 0;
            decimal ExpectedChowDeck = 0;
            decimal ExpectedThirdParty = 0;

            var transactions = _repositoryManager.Order.OrderSessions(restaurantId, false)
            .Where(c => c.IsPaid == true)
            .Where(c => c.SessionId == sessionId && (c.HasRefunds == false || c.TotalAmount < 0))
            .ToList();

            if (transactions.Any()) 
            {
                foreach (var transaction in transactions)
                {
                    foreach (var channel in transaction.Transaction.TransactionChannels)
                    { 
                        if (channel.Channel == Channel.Cash.ToString())
                            {
                                ExpectedCash += channel.AmountPaid;
                            }

                        if (channel.Channel == Channel.Card.ToString())
                            {
                                ExpectedCard += channel.AmountPaid;
                            }

                        if (channel.Channel == Channel.Transfer.ToString())
                            {
                                ExpectedTransfer += channel.AmountPaid;
                            }
                        if (channel.Channel == Channel.ChowDeck.ToString())
                        {
                            ExpectedChowDeck += channel.AmountPaid;
                        }
                        if (channel.Channel == Channel.ThirdParty.ToString())
                            {
                                ExpectedThirdParty += channel.AmountPaid;
                            }

                    }
                }
            }

            //Get Expected Values
            existingSession.Data.ExpectedCard = ExpectedCard;
            existingSession.Data.ExpectedCash = ExpectedCash;
            existingSession.Data.ExpectedTransfer = ExpectedTransfer;
            existingSession.Data.ExpectedChowDeck = ExpectedChowDeck;
            existingSession.Data.ExpectedThirdParty = ExpectedThirdParty;
            //Get Variance
            existingSession.Data.CardVariance = existingSession.Data.ActualCard - ExpectedCard;
            existingSession.Data.CashVariance = existingSession.Data.ActualCash - ExpectedCash;
            existingSession.Data.TransferVariance = existingSession.Data.ActualTransfer - ExpectedTransfer;
            existingSession.Data.ChowDeckVariance = existingSession.Data.ActualChowDeck - ExpectedChowDeck;
            existingSession.Data.ThirdPartyVariance = existingSession.Data.ActualThirdParty - ExpectedThirdParty;


            var result = await _repositoryManager.Session.UpdateSession(existingSession.Data, true);
           
                return new ServiceResponseModel<GetSessionDto>()
                {
                    Data = mapper.Map<GetSessionDto>(result.Data),
                    Message = result.Message,
                    Status = result.Status
                };
            
        }

        public async Task InitiateResolveSessionJob(string sessionId, string restaurantId)
        {
            string cronExpression = Cron.Hourly(2);
            await Task.Run(() =>  RecurringJob.AddOrUpdate<SessionService> ("ResolveSession", c => c.ResolveSession(sessionId, restaurantId, true), cronExpression));
            //await Task.Run(() => BackgroundJob.Enqueue(() => ResolveSession(sessionId, restaurantId, true)));
        }

        public async Task StopJobForResolveSession()
        {
            await Task.Run(() => RecurringJob.RemoveIfExists("ResolveSession"));
        }

        public async Task<ServiceResponseModel<GetSessionDto>> ToggleSession(string SessionId)
        {
            var checkForSession = await _repositoryManager.Session.GetSession(SessionId, true);

            if(checkForSession.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetSessionDto>()
                {
                    Message = "Session not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForSession.Data.IsActive = !checkForSession.Data.IsActive;
            var updateResult = await _repositoryManager.Session.UpdateSession(checkForSession.Data, true);

            return new ServiceResponseModel<GetSessionDto>()
            {
               
                Data = mapper.Map<GetSessionDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

       
    }
}
