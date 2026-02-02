using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IRoleRepository
    {
        Task<ServiceResponseModel<List<UserRole>>> GetAllUserRoles(bool trackChanges);

        Task<ServiceResponseModel<UserRole>> AddUserRole(UserRole userRole, bool trackChanges);
        Task<ServiceResponseModel<UserRole>> AddUserRoles(List<UserRole> userRole, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveUserRole(UserRole userRole);

        Task<ServiceResponseModel<UserRole>> GetUserRole(string userRoleId, bool trackChanges);
        Task<ServiceResponseModel<UserRole>> GetByName(string roleName, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<UserRole>>> GetUserRolesByRes(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<UserRole>> UpdateUserRole(UserRole newUserRole, bool trackChanges);
    }
}
