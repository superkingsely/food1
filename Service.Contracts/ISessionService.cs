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
    public interface ISessionService
    {
        Task<ServiceResponseModel<List<GetSessionDto>>> GetAllSessions();
        Task<ServiceResponseModel<List<GetSessionDto>>> GetAllSessionsByRestaurant(DateFilter model, string restaurantId, string revCenterId, string status, bool trackChanges);

        Task<ServiceResponseModel<GetSessionDto>> GetSession(string sessionId, bool trackChanges);

        Task<ServiceResponseModel<GetSessionDto>> AddSession(AddSessionDto sessionDto, bool trackChanges);
        Task<ServiceResponseModel<GetSessionDto>> ResolveSession(string sessionId, string restaurantId, bool trackChanges);
        Task InitiateResolveSessionJob(string sessionId, string restaurantId);
        Task StopJobForResolveSession();

        //Task<ServiceResponseModel<GetSessionDto>> UpdateSession(string SessionId, UpdateSessionDto model);
        Task<ServiceResponseModel<GetSessionDto>> SessionUpdate(CloseSessionDto model, string userId, string sessionStatus, bool trackChanges);

        Task<ServiceResponseModel<GetSessionDto>> ToggleSession(string sessionId);
    }
}
