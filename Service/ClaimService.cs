using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using AutoMapper;
using Contracts;
using Service.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Service
{
    public class ClaimService : IClaimService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        private readonly JWT _jwt;
        public UserManager<BaseUser> UserManager { get; }
        public RoleManager<IdentityRole> RoleManager { get; }

        public ClaimService(IRepositoryManager repositoryManager, RoleManager<IdentityRole> roleManager, 
           UserManager<BaseUser> userManager, IOptions<JWT> options, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _jwt = options.Value;
            RoleManager = roleManager;
           
            UserManager = userManager;
            this.mapper = mapper;

        }

        public async Task<ServiceResponseModel<GetRoleClaimDto>> AddClaimAsync(AddClaimDto claim)
        {
            var getExistingClaimResult = await _repositoryManager.CustomClaim
                .GetByNameAndAliasAsync(claim.Name, claim.Alias, true);

            if(getExistingClaimResult.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetRoleClaimDto>()
                {
                    Message = "Claim name already taken.",
                    Status = ResponseStatus.Failed
                };
            }
            else
            {
                var claimToCreate = new CustomClaim()
            {
                Name = claim.Name,
                Alias = claim.Alias,
                Description = claim.Description

            };

                var addResult = await _repositoryManager.CustomClaim.CreateClaimAsync(claimToCreate);

                if(addResult.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetRoleClaimDto>()
                    {
                        Status = addResult.Status,
                        Message = addResult.Message
                    };
                }
                else
                {
                    return new ServiceResponseModel<GetRoleClaimDto>()
                    {
                        Status = ResponseStatus.Success,
                        Message = "success.",
                        Data = mapper.Map<GetRoleClaimDto>(addResult.Data),
                    };
                }
            }
        }

        public async Task<ServiceResponseModel<GetRoleWithClaimsDto>> AddClaimsToRoleAsync(RemoveOrAssignClaimsToRoleDto model)
        {
            var checkIfRoleExistsResult = await _repositoryManager.Role.GetUserRole(model.RoleId, true);//RoleManager.FindByNameAsync(model.Role);
            
            if(checkIfRoleExistsResult.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Role does not exist."
                };
            }
            else
            {
                var roleClaimToAdd = new List<RoleClaim>();
                var invalidClaimIds = new List<string>();
                var takenClaimIds = new List<string>();

                foreach(var claimId in model.ClaimIds)
                {
                    var getClaimResult = await _repositoryManager.CustomClaim
                        .GetClaimByIdAsync(claimId, true);

                    if(getClaimResult.Status == ResponseStatus.NotFound)
                    {
                        invalidClaimIds.Add(claimId);

                        return new ServiceResponseModel<GetRoleWithClaimsDto> ()
                        {
                            Status = ResponseStatus.Failed,
                            Message = "Claim does not exist"
                        };
                    }

                    var getExistingRoleClaimResult = await _repositoryManager.RoleClaim
                        .GetByRoleAndClaimIdsAsync(model.RoleId, getClaimResult.Data.Id, true);

                    if(getExistingRoleClaimResult.Status == ResponseStatus.Success)
                    {
                        takenClaimIds.Add(claimId);
                        
                        return new ServiceResponseModel<GetRoleWithClaimsDto> ()
                        {
                            Status = ResponseStatus.Failed,
                            Message = $"Claim {getClaimResult.Data.Alias} has already been added"
                        };

                    }

                    roleClaimToAdd.Add(new RoleClaim()
                    {
                        RoleId = checkIfRoleExistsResult.Data.Id,
                        ClaimId = getClaimResult.Data.Id,
                        RestaurantId = model.RestaurantId
                    });
                }

                var isCreatedSuccesfullyResult = await _repositoryManager.RoleClaim.CreateMultipleRoleClaimsAsync(roleClaimToAdd);

                if(isCreatedSuccesfullyResult.Status  == ResponseStatus.Success)
                {
                    var getClaims = await _repositoryManager.RoleClaim
                        .GetRoleClaimsByRoleAsync(model.RoleId, model.RestaurantId, false);

                    return new ServiceResponseModel<GetRoleWithClaimsDto>()
                    {
                        Status = ResponseStatus.Success,
                        Message = "success.",
                        Data = new GetRoleWithClaimsDto()
                        {
                            RoleId = model.RoleId,
                            RoleName = checkIfRoleExistsResult.Data.Name,
                            Claims = getClaims.Data.Select(c => new GetRoleClaimDto()
                            {
                                Id = c.Claim.Id,
                                Alias = c.Claim.Alias,
                                Name = c.Claim.Name
                            }).ToList(),
                        }
                    };
                }
                else
                {
                    return new ServiceResponseModel<GetRoleWithClaimsDto>()
                    {
                        Message = "Failed to add roleclaims",
                        Status = ResponseStatus.Failed
                    };
                }
            }
        }

        //Add default claims To Role For Quick Onboarding 
        public async Task<ServiceResponseModel<GetRoleWithClaimsDto>> AddDefaultClaims(string restaurantId, string roleId)
        {
            var role = await _repositoryManager.CustomClaim.GetAllClaimsAsync(true);
            if (role == null)
            {
                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Message = "Claims Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            var checkIfRoleExistsResult = await _repositoryManager.Role.GetUserRole(roleId, true);
            
            if(checkIfRoleExistsResult.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Role does not exist."
                };
            }

            var roleClaimToAdd = new List<RoleClaim>();
            var invalidClaimIds = new List<string>();
            var takenClaimIds = new List<string>();

            if (checkIfRoleExistsResult.Data.Name == "Super Admin")
            {
                // var claimsToAdd = new RemoveOrAssignClaimsToRoleDto()
                // {
                //     RestaurantId = restaurantId,
                //     RoleId = roleId,
                //     ClaimIds = {"7fcab8a0-6cbd-48bc-a159-80ae1c91e136", "4f2811af-e940-453b-93e0-0170a07d394f"}

                // };
               

                foreach(var claimId in role.Data)
                {
                    // var getClaimResult = await _repositoryManager.CustomClaim
                    //     .GetClaimByIdAsync(claimId., true);

                    // if(getClaimResult.Status == ResponseStatus.NotFound)
                    // {
                    //     invalidClaimIds.Add(claimId);

                    //     return new ServiceResponseModel<GetRoleWithClaimsDto> ()
                    //     {
                    //         Status = ResponseStatus.Failed,
                    //         Message = "Claim does not exist"
                    //     };
                    // }

                    // var getExistingRoleClaimResult = await _repositoryManager.RoleClaim
                    //     .GetByRoleAndClaimIdsAsync(roleId, getClaimResult.Data.Id, true);

                    // if(getExistingRoleClaimResult.Status == ResponseStatus.Success)
                    // {
                    //     takenClaimIds.Add(claimId);
                        
                    //     return new ServiceResponseModel<GetRoleWithClaimsDto> ()
                    //     {
                    //         Status = ResponseStatus.Failed,
                    //         Message = $"Claim {getClaimResult.Data.Alias} has already been added"
                    //     };

                    // }

                    roleClaimToAdd.Add(new RoleClaim()
                    {
                        RoleId = checkIfRoleExistsResult.Data.Id,
                        ClaimId = claimId.Id,
                        RestaurantId = restaurantId
                    });
                }

            }                           

                var isCreatedSuccesfullyResult = await _repositoryManager.RoleClaim.CreateMultipleRoleClaimsAsync(roleClaimToAdd);

                if(isCreatedSuccesfullyResult.Status  == ResponseStatus.Success)
                {
                    var getClaims = await _repositoryManager.RoleClaim
                        .GetRoleClaimsByRoleAsync(roleId, restaurantId, false);

                    return new ServiceResponseModel<GetRoleWithClaimsDto>()
                    {
                        Status = ResponseStatus.Success,
                        Message = "success.",
                        Data = new GetRoleWithClaimsDto()
                        {
                            RoleId = roleId,
                            RoleName = checkIfRoleExistsResult.Data.Name,
                            Claims = getClaims.Data.Select(c => new GetRoleClaimDto()
                            {
                                Id = c.Claim.Id,
                                Alias = c.Claim.Alias,
                                Name = c.Claim.Name
                            }).ToList(),
                        }
                    };
                }
                else
                {
                    return new ServiceResponseModel<GetRoleWithClaimsDto>()
                    {
                        Message = "Failed to add roleclaims",
                        Status = ResponseStatus.Failed
                    };
                }
            
        }

        public async Task<ServiceResponseModel<GetRoleWithClaimsDto>> UserRoleWithClaims(string idNumber, string pin)  
        {
            var staff = await _repositoryManager.Staff.GetStaffByDets(idNumber, pin, false);
            if (staff.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Status = ResponseStatus.NotFound,
                    Message = "Staff not found"
                };

            }

            if(staff.Data.User.HashedPin != pin)
            {
                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Pin Is Incorrect"
                };
            }

            var getRoleResult =  await _repositoryManager.Role.GetUserRole(staff.Data.RoleId, false); 

            if(getRoleResult.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Status = ResponseStatus.NotFound,
                    Message = "Role not found"
                };
            }
            else if(getRoleResult.Status == ResponseStatus.Success)
            {
                var getClaimsResult = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(staff.Data.RoleId,
                    staff.Data.RestaurantId, false);

                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Message = "Success",
                    Status = ResponseStatus.Success,
                    Data = new GetRoleWithClaimsDto()
                    {
                        RoleId = staff.Data.RoleId,
                        UserId = staff.Data.Id,
                        RoleName = getRoleResult.Data.Name,
                        Claims = getRoleResult != null ?
                        getClaimsResult.Data.Select(c => new GetRoleClaimDto()
                        {
                            Name = c.Claim.Name,
                            Alias = c.Claim.Alias,
                            Id = c.Claim.Id
                        }).ToList() : new List<GetRoleClaimDto>()
                    }
                };
            }
            else
            {
                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Message = "Failed",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<GetRoleWithClaimsDto>> GetRoleWithClaims(string roleId, string restaurantId)  
        {
            var getRoleResult =  await _repositoryManager.Role.GetUserRole(roleId, false); //await RoleManager.FindByNameAsync(roleName);

            if(getRoleResult.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Status = ResponseStatus.NotFound,
                    Message = "Role not found"
                };
            }
            else if(getRoleResult.Status == ResponseStatus.Success)
            {
                var getClaimsResult = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(roleId,
                    restaurantId, false);

                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Message = "Success",
                    Status = ResponseStatus.Success,
                    Data = new GetRoleWithClaimsDto()
                    {
                        RoleId = roleId,
                        RoleName = getRoleResult.Data.Name,
                        Claims = getRoleResult != null ?
                        getClaimsResult.Data.Select(c => new GetRoleClaimDto()
                        {
                            Name = c.Claim.Name,
                            Alias = c.Claim.Alias,
                            Id = c.Claim.Id
                        }).ToList() : new List<GetRoleClaimDto>()
                    }
                };
            }
            else
            {
                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Message = "Failed",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<GetRoleWithClaimsDto>> POSGetRoleWithClaims(string roleName, string restaurantId)  
        {
            var getRoleResult =  await _repositoryManager.Role.GetByName(roleName, restaurantId, false); //await RoleManager.FindByNameAsync(roleName);

            if(getRoleResult.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Status = ResponseStatus.NotFound,
                    Message = "Role not found"
                };
            }
            else if(getRoleResult.Status == ResponseStatus.Success)
            {
                var getClaimsResult = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(getRoleResult.Data.Id,
                    restaurantId, false);

                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Message = "Success",
                    Status = ResponseStatus.Success,
                    Data = new GetRoleWithClaimsDto()
                    {
                        RoleId = getRoleResult.Data.Id,
                        RoleName = getRoleResult.Data.Name,
                        Claims = getRoleResult != null ?
                        getClaimsResult.Data.Select(c => new GetRoleClaimDto()
                        {
                            Name = c.Claim.Name,
                            Alias = c.Claim.Alias,
                            Id = c.Claim.Id
                        }).ToList() : new List<GetRoleClaimDto>()
                    }
                };
            }
            else
            {
                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Message = "Failed",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async ValueTask<ServiceResponseModel<bool>> AddClaimsToUser(ClaimRequestForUser claimRequestForUser)
        {
            RoleManager.Roles.Where(c => c.Name == claimRequestForUser.UserId);
            var existingUser = await UserManager.FindByIdAsync(claimRequestForUser.UserId);
            if (existingUser is null)
            {
              return new ServiceResponseModel<bool>()
                    {
                        Message = "User Not Found",
                        Status = ResponseStatus.NotFound
                    };
            }

            var userClaims = await UserManager.GetClaimsAsync(existingUser);

            foreach (var claim in claimRequestForUser.Claims)
            {
                if (!userClaims.Any(c => c.Value == claim))
                {
                    await UserManager.AddClaimAsync(existingUser, new Claim(ClaimTypes.Actor, claim));
                }
            }

                return new ServiceResponseModel<bool>()
                    {
                        Message = "Claim Added Successfully",
                        Status = ResponseStatus.Success
                    };

        }

        public async Task<ServiceResponseModel<GetClaimDto>> GetClaimByRole(string rolename, bool trackChanges)
        {
            var role = await RoleManager.Roles.SingleOrDefaultAsync(c => c.Name == rolename);
            if (role == null)
            {
                return new ServiceResponseModel<GetClaimDto>()
                {
                    Message = "Role Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            var result = await RoleManager.GetClaimsAsync(role);
                return new ServiceResponseModel<GetClaimDto>()
                {
                    Data = mapper.Map<GetClaimDto>(result),
    
                };
          
        }

        public async Task<ServiceResponseModel<List<GetRoleClaimDto>>> GetAllCliams(bool trackChanges)
        {
            var role = await _repositoryManager.CustomClaim.GetAllClaimsAsync(trackChanges) ;
            if (role == null)
            {
                return new ServiceResponseModel<List<GetRoleClaimDto>>()
                {
                    Message = "Role Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            //var result = await RoleManager.GetClaimsAsync(role);
                return new ServiceResponseModel<List<GetRoleClaimDto>>()
                {
                    Data = mapper.Map<List<GetRoleClaimDto>>(role.Data),
                     Message = role.Message,
                    Status = role.Status
    
                };
          
        }

        public async Task<ServiceResponseModel<GetClaimDto>> GetClaimByUser(string userId, bool trackChanges)
        {
            var user = await _repositoryManager.User.GetUserById(userId, trackChanges);
            if (user == null)
            {
                return new ServiceResponseModel<GetClaimDto>()
                {
                    Message = "User Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            var claims = (await UserManager.GetClaimsAsync(user)).Select(c => c.Value).ToList();

                return new ServiceResponseModel<GetClaimDto>()
                {
                    Data = new GetClaimDto ()
                    {
                        Claims = claims
                    }
                };
          
        }

        public async ValueTask<ServiceResponseModel<bool>> UpdateUserClaims(ClaimRequestForUser claimRequestForUser)
        {
            var existingUser = await UserManager.FindByIdAsync(claimRequestForUser.UserId);
            if (existingUser is null)
            {return new ServiceResponseModel<bool>()
                    {
                        Message = "User Not Found",
                        Status = ResponseStatus.NotFound
                    };
            }

            var userClaims = await UserManager.GetClaimsAsync(existingUser);

            await UserManager.RemoveClaimsAsync(existingUser, userClaims);

            return await AddClaimsToUser(claimRequestForUser);

        }

        
        public async ValueTask<ServiceResponseModel<bool>> RemoveClaimsFromUser(ClaimRequestForUser claimRequestForUser)
        {
            var existingUser = await UserManager.FindByIdAsync(claimRequestForUser.UserId);

            if (existingUser is null)
            {
                return new ServiceResponseModel<bool>()
                    {
                        Message = "User Not Found",
                        Status = ResponseStatus.NotFound
                    };
            }

            var userClaims = await UserManager.GetClaimsAsync(existingUser);

            foreach (var claim in claimRequestForUser.Claims)
            {
                if (!userClaims.Any(c => c.Value == claim))
                {
                  var remove =  await UserManager.RemoveClaimAsync(existingUser, new Claim(ClaimTypes.Actor, claim));
                  if (remove is null)
                  {
                        return new ServiceResponseModel<bool>()
                        {
                            Message = "Failed to remove claims",
                            Status = ResponseStatus.Success
                        };
                  }
                }
                
            }

                return new ServiceResponseModel<bool>()
                {
                    Message = "Claims Removed Successfully",
                    Status = ResponseStatus.Success
                };

        }

        public async Task<ServiceResponseModel<GetRoleWithClaimsDto>> RemoveClaimsFromRole(RemoveOrAssignClaimsToRoleDto model)
        {
            var getRoleResult = await _repositoryManager.Role.GetUserRole(model.RoleId, true); //await RoleManager.FindByNameAsync(model.Role);

            if (getRoleResult.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Message = "Role not found",
                    Status = ResponseStatus.NotFound,
                };
            }
            else
            {
                foreach (var claimId in model.ClaimIds)
                {
                    var getClaimResult = await _repositoryManager.CustomClaim
                        .GetClaimByIdAsync(claimId, true);

                    if(getClaimResult.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetRoleWithClaimsDto>()
                        {
                            Message = $"Invalid claim id: {claimId}",
                            Status = ResponseStatus.Failed
                        };
                    }
                    else
                    {
                        var getRoleClaimResult = await _repositoryManager.RoleClaim
                            .GetByRoleAndClaimIdsAsync(model.RoleId, getClaimResult.Data.Id, true);

                        if (getRoleClaimResult.Status == ResponseStatus.NotFound)
                        {
                            return new ServiceResponseModel<GetRoleWithClaimsDto>()
                            {
                                Status = ResponseStatus.Failed,
                                Message = "Invalid role claim"
                            };
                        }
                        else
                        {
                            var removeResult = await _repositoryManager.RoleClaim
                                .RemoveRoleClaimAsync(getRoleClaimResult.Data);

                            if(removeResult.Status != ResponseStatus.Success)
                            {
                                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                                {
                                    Message = removeResult.Message,
                                    Status = ResponseStatus.Failed
                                };
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }

                }

                var getClaims = await _repositoryManager.RoleClaim
                 .GetRoleClaimsByRoleAsync(model.RoleId, model.RestaurantId, true);

                return new ServiceResponseModel<GetRoleWithClaimsDto>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = new GetRoleWithClaimsDto()
                    {
                        RoleId = model.RoleId,
                        RoleName = getRoleResult.Data.Name,
                        Claims = getClaims.Data.Select(c => new GetRoleClaimDto()
                        {
                            Id = c.Claim.Id,
                            Alias = c.Claim.Alias,
                            Name = c.Claim.Name
                        }).ToList(),
                    }
                };
            }
        }
    }
}