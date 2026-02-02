using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IRoleService
    {
        //Task<ServiceResponseModel<List<GetRoleDto>>> GetAllRoles();
        Task<ServiceResponseModel<List<GetRoleDto>>> GetAllRoleByRestaurant(string restaurantId, bool trackChanges);
        //Task<ServiceResponseModel<List<GetRoleClaimsDto>>> GetAllRoleClaimsByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnRoleDto, RoleFilterDto>>> GetAllRoleClaimsByRestaurant(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetRoleDto>> GetRole(string roleId, bool trackChanges);

        Task<ServiceResponseModel<GetRoleDto>> AddRole(AddRoleDto RoleDto, bool trackChanges);

        Task<ServiceResponseModel<GetRoleDto>> UpdateRole(string roleId, UpdateRoleDto model);

        Task<ServiceResponseModel<GetRoleDto>> ToggleRole(string roleId);
    }
}
