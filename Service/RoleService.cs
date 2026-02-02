using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class RoleService : IRoleService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public RoleService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetRoleDto>> AddRole(AddRoleDto roleDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(roleDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRoleDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var check = await _repositoryManager.Role.GetUserRolesByRes(roleDto.RestaurantId, trackChanges);
            if (check.Data.Any(c => c.Name == roleDto.RoleName))
            {
                return new ServiceResponseModel<GetRoleDto>()
                {
                    Message = "Role Already Exists",
                    Status = ResponseStatus.BadRequest
                };

            }
           
                var roleToAdd = new UserRole()
                {
                    Name = roleDto.RoleName.Trim(),
                    RestaurantId = roleDto.RestaurantId,
                    Alias = roleDto.Alias
                };

                var createResult = await _repositoryManager.Role.AddUserRole
                    (roleToAdd, trackChanges);

                return new ServiceResponseModel<GetRoleDto>()
                {
                    Data = mapper.Map<GetRoleDto>(createResult.Data),
                    Message = createResult.Message,
                    Status = createResult.Status
                };

    

            
        }

        public async Task<ServiceResponseModel<GetRoleDto>> GetRole(string roleId, bool trackChanges)
        {
            var result = await _repositoryManager.Role.GetUserRole(roleId, trackChanges);

            return new ServiceResponseModel<GetRoleDto>()
            {
                Data = mapper.Map<GetRoleDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };

        }

        public async Task<ServiceResponseModel<List<GetRoleDto>>> GetAllRoleByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetRoleDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var Roles = await _repositoryManager.Role.GetUserRolesByRes(restaurantId, false);

            return new ServiceResponseModel<List<GetRoleDto>>()
            {
                Data = mapper.Map<List<GetRoleDto>>(Roles.Data),
                Message = Roles.Message,
                Status = Roles.Status
            };
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnRoleDto, RoleFilterDto>>> GetAllRoleClaimsByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnRoleDto, RoleFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            //var roles = await _repositoryManager.RoleClaim.GetRoleClaimsByRes(restaurantId, trackChanges);

            var roles = _repositoryManager.RoleClaim.ListAllRoleClaims(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .ToList();

            var roleGroup = roles.GroupBy(c => new
            {
                Role = c.Role,
            });

             var idGroup = roles.GroupBy(c => new
            {
                RoleId = c.RoleId,
            });
        
             var claimGroup = roles.GroupBy(c => new
            {
                Claim = c.Claim,
            });
             var claimIdGroup = roles.GroupBy(c => new
            {
                ClaimId = c.ClaimId,
            });

            var roleList = new List<RoleClaimReportDto>();
            foreach(var role in roleGroup)
            {
                var roleReportDto =  new RoleClaimReportDto();
                foreach(var roleId in role)
                {
                    var getClaims = await _repositoryManager.RoleClaim
                    .GetRoleClaimsByRoleAsync(roleId.RoleId, restaurantId, trackChanges);

                    var claims = new GetRoleWithClaimsDto()
                        {
                            RoleId = roleId.RoleId,
                            RoleName = roleId.Role.Name,
                            Claims = getClaims.Data.Select(c => new GetRoleClaimDto()
                            {
                                Id = c.Claim.Id,
                                Alias = c.Claim.Alias,
                                Name = c.Claim.Name
                            }).ToList(),
                        } ;
                    roleReportDto.RoleClaims = claims;   

                    

                }
                
                roleReportDto.Role = role.Key.Role.Name;   
                // var group = role.Select(d => new GetRoleClaimsDto()
                // {
                //     RoleId = d.RoleId,
                //     RoleName = d.Role.Name,
                //     ClaimId = d.ClaimId,
                //     Claim = d.Claim.Name,
                //     RestaurantId = d.RestaurantId

                // }).ToList();    

                // roleReportDto.Roles = group;
                // roleReportDto.Response = new GetRoleClaimsDto ()
                // {
                //     RoleId = group.

                // };  
                roleList.Add(roleReportDto);
            }

            var toReturn = new ToReturnRoleDto()
            {
                Role = roleList,
                Total = new GetRoleClaimsDto ()
                {
                    RoleName = roleGroup.ToString(),
                    RoleId = idGroup.ToString(),
                    RestaurantId = restaurant.Data.Name,
                    ClaimId = claimIdGroup.ToString(),
                    Claim = claimGroup.ToString()
                    
                }


            };

           

            return new ServiceResponseModel<ReportResult<ToReturnRoleDto, RoleFilterDto>>()
            {
               Data = new ReportResult<ToReturnRoleDto, RoleFilterDto>()
               {
                    Result = toReturn,
                    ParamFilter = new RoleFilterDto()
                        {
                            RestaurantId = restaurantId != null ? restaurant.Data.Name : "All",
                        }

               },
               Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<GetRoleDto>> UpdateRole(string roleId, UpdateRoleDto model)
        {
            var checkForRole = await _repositoryManager.Role.GetUserRole(roleId, true);

            if (checkForRole.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRoleDto>()
                {
                    Message = "Role does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForRole.Data.Name = String.IsNullOrWhiteSpace(model.RoleName) ? checkForRole.Data.Name : model.RoleName;

            var updateResult = await _repositoryManager.Role.UpdateUserRole(checkForRole.Data, true);


            return new ServiceResponseModel<GetRoleDto>()
            {
                Data = mapper.Map<GetRoleDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetRoleDto>> ToggleRole(string roleId)
        {
            var checkForRole = await _repositoryManager.Role.GetUserRole(roleId, true);

            if (checkForRole.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRoleDto>()
                {
                    Message = "Role not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForRole.Data.IsActive = !checkForRole.Data.IsActive;
            var updateResult = await _repositoryManager.Role.UpdateUserRole(checkForRole.Data, true);

            return new ServiceResponseModel<GetRoleDto>()
            {
                Data = mapper.Map<GetRoleDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }



    }
}
