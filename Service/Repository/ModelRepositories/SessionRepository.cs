using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    public class SessionRepository : RepositoryBase<Session>, ISessionRepository
    {
        public SessionRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<Session>> AddSession(Session Session, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(Session);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Session>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == Session.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Session>()
                {
                    Message = "Failed to create Session",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<Session> ListAllSession ( bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

        public async Task<ServiceResponseModel<List<Session>>> GetAllSessions(bool trackChanges)
        {
            var  Sessions=  await ListAll(trackChanges)
            .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .Include(c => c.ClosedBy)
                .Include(c => c.User)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(Sessions.Count <= 0)
            {
                return new ServiceResponseModel<List<Session>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Session>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Session>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = Sessions
                };
            } 
        }

        public async Task<ServiceResponseModel<List<Session>>> GetAllSessionsByRestaurantId(DateFilter model, string restaurantId, string revCenterId, string status, bool trackChanges)
        {
            var sessions = await ListAll(trackChanges)
               .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .Include(c => c.ClosedBy)
                .Include(c => c.User)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .Where(c => (string.IsNullOrEmpty(revCenterId) || c.RevenueCenterId == revCenterId))
                .Where(c => (string.IsNullOrEmpty(status) || c.Status == status))
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (sessions.Count <= 0)
            {
                return new ServiceResponseModel<List<Session>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Session>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Session>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = sessions
                };
            }
        }

        public async Task<ServiceResponseModel<Session>> GetSession(string sessionId, bool trackChanges)
        {
             var session = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .Include(c => c.ClosedBy)
                .Include(c => c.User)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == sessionId);

            if(session is null)
            {
                return new ServiceResponseModel<Session>()
                {
                    Message = "Session not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Session>()
                {
                    Data = session,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveSession(Session Session)
        {
            if(!await Delete(Session))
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

        public async Task<ServiceResponseModel<Session>> UpdateSession(Session newSession, bool trackChanges)
        {
            await Update(newSession);
            return await GetSession(newSession.Id, trackChanges);
        }
    }
}
