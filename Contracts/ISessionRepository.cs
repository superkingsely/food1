using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface ISessionRepository
    {
        IQueryable<Session> ListAllSession ( bool trackChanges);
        Task<ServiceResponseModel<List<Session>>> GetAllSessions(bool trackChanges);
        Task<ServiceResponseModel<List<Session>>> GetAllSessionsByRestaurantId(DateFilter model, string restaurantId, string revCenterId, string status, bool trackChanges);

        Task<ServiceResponseModel<Session>> AddSession(Session Session, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveSession(Session Session);

        Task<ServiceResponseModel<Session>> GetSession(string SessionId, bool trackChanges);

        Task<ServiceResponseModel<Session>> UpdateSession(Session newSession, bool trackChanges);
    }
}
