using System;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using System.Text;
using AutoMapper;
using Contracts;
using Service.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Fare;
using Entities.Utilities;
using Entities.DataTransferObjects.Integrations.Bond;

namespace Service
{
    public class UserService : IUserService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly ICommsService _commsService;
        //private readonly IRepositoryBase repositoryBase();
        private readonly IMapper mapper;
        private readonly JWT _jwt;

        public SignInManager<BaseUser> SignInManager { get; }

        public UserManager<BaseUser> UserManager { get; }
        public RoleManager<IdentityRole> RoleManager { get; }

        public UserService(IRepositoryManager repositoryManager, ICommsService commsService, RoleManager<IdentityRole> roleManager, SignInManager<BaseUser>
            signInManager, UserManager<BaseUser> userManager, IOptions<JWT> options, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _commsService = commsService;
            _jwt = options.Value;
            RoleManager = roleManager;
            SignInManager = signInManager;
            UserManager = userManager;
            this.mapper = mapper;

        }

        public async Task<ServiceResponseModel<AdminResponse>> CreateAdmin(CreateAdminDto adminDto, bool trackChanges)
        {
            var user = await UserManager.FindByEmailAsync(adminDto.Email);

            if (user is not null)
            {
                return new ServiceResponseModel<AdminResponse>()
                {
                    Message = "User Already Exists",
                    Status = ResponseStatus.Failed
                };
            }

            var phoneCheck = await UserManager.Users.Where(x => x.RoleName == "Admin").AnyAsync(c => c.PhoneNumber == adminDto.PhoneNumber);
            if (phoneCheck is true)
            {
                return new ServiceResponseModel<AdminResponse>()
                {
                    Message = "Phone Number already in use",
                    Status = ResponseStatus.Failed
                };
            }

            var userCheck = await UserManager.Users.Where(x => x.RoleName == "Admin").AnyAsync(c => c.UserName == adminDto.UserName);
            if (userCheck is true)
            {
                return new ServiceResponseModel<AdminResponse>()
                {
                    Message = "UserName Already Exists",
                    Status = ResponseStatus.Failed
                };
            }

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(adminDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<AdminResponse>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var IdNumber = await GenerateIdNumber();

            var userContact = new BaseUser()
            {
                RoleName = adminDto.RoleName,
                HashedPassword = adminDto.HashedPassword,
                HashedPin = adminDto.HashedPin,
                UserType = UserType.Admin,
                FirstName = adminDto.FirstName,
                LastName = adminDto.LastName,
                UserName = adminDto.UserName,
                Email = adminDto.Email,

            };

            if (await RoleManager.FindByNameAsync(adminDto.RoleName) == null)
            {
                return new ServiceResponseModel<AdminResponse>()
                {
                    Message = "RoleName Does Not Exist",
                    Status = ResponseStatus.Failed
                };
            }

            var result = await UserManager.CreateAsync(userContact, adminDto.HashedPassword);

            if (result.Succeeded is false)
            {
                return new ServiceResponseModel<AdminResponse>()
                {
                    Message = "Error Creating User:" + result.Errors.Select(c => c.Description).First(),
                    Status = ResponseStatus.Failed
                };
            }
            else
            {
                Admin admin = new Admin()
                {
                    Id = userContact.Id,
                    FirstName = adminDto.FirstName,
                    LastName = adminDto.LastName,
                    PhoneNumber = adminDto.PhoneNumber,
                    IdNumber = IdNumber,
                    IsAdmin = true,
                    IsActive = true,
                    UserId = userContact.Id,
                    Email = adminDto.Email,
                    UserName = adminDto.UserName,
                    RestaurantId = adminDto.RestaurantId

                };

                var createAdmin = await _repositoryManager.Admin.AddAdmin(admin, trackChanges);

                if (createAdmin is null)
                {
                    return new ServiceResponseModel<AdminResponse>()
                    {
                        Message = "Failed to Create Admin",
                        Status = ResponseStatus.Failed
                    };
                }
                else
                {
                    return new ServiceResponseModel<AdminResponse>()
                    {
                        Data = new AdminResponse()
                        {
                            AdminId = createAdmin.Data.Id
                        },
                        Message = "Admin Created Successfully",
                        Status = ResponseStatus.Success
                    };
                }
            }
        }

        public async Task<ServiceResponseModel<CreateResponse>> CreateStaff(AddStaffDto staffDto, bool trackChanges)
        {
            if (staffDto.Email is not null)
            {
                var user = await UserManager.FindByEmailAsync(staffDto.Email);

                if (user is not null)
                {
                    return new ServiceResponseModel<CreateResponse>()
                    {
                        Message = "Email Already In Use",
                        Status = ResponseStatus.Failed
                    };
                }
            }
            

            var phoneCheck = await UserManager.Users.AnyAsync(c => c.PhoneNumber == staffDto.PhoneNumber);
            if (phoneCheck is true)
            {
                return new ServiceResponseModel<CreateResponse>()
                {
                    Message = "Phone Number already in use",
                    Status = ResponseStatus.Failed
                };
            }

            var userCheck = await UserManager.Users.AnyAsync(c => c.UserName == staffDto.UserName);
            if (userCheck is true)
            {
                return new ServiceResponseModel<CreateResponse>()
                {
                    Message = "UserName Already In Use",
                    Status = ResponseStatus.Failed
                };
            }
            
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(staffDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<CreateResponse>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var role = await _repositoryManager.Role.GetUserRole(staffDto.RoleId, trackChanges);

            if(role.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<CreateResponse>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Role does not exist."
                };
            }

            var increment = _repositoryManager.Staff.ListAllStaff(trackChanges)
            .Where(c => c.RestaurantId == staffDto.RestaurantId)
            .Count();

             incrementNumber:
             increment++;

            var IdNumber =  restaurant.Data.Code + string.Format("{0:000}", increment);

            var checkResult = await _repositoryManager.Staff.ListAllStaff(trackChanges)
            .FirstOrDefaultAsync(c => c.IdNumber == IdNumber) == null;

            if (checkResult is false)
            {
                goto incrementNumber;
            }

           // var IdNumber = await GenerateIdNumber();

            

            // var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(staffDto.RevenueCenterId, trackChanges);
            // if (revenueCenter.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<CreateResponse>()
            //     {
            //         Message = "RevenueCenter Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var dictionary =  HashUtility.GenerateHash(staffDto.HashedPin);

            var userContact = new BaseUser()
            {
                RoleName = staffDto.RoleName,
                HashedPassword = staffDto.HashedPassword,
                HashedPin = staffDto.HashedPin,
                UserType = UserType.Staff,
                FirstName = staffDto.FirstName,
                LastName = staffDto.LastName,
                UserName = staffDto.UserName,
                Email = staffDto.Email,
                EncryptPin = dictionary["Hash"],
                Salt = dictionary["Salt"],
            };

            if (await RoleManager.FindByNameAsync(staffDto.RoleName) == null)
            {
                return new ServiceResponseModel<CreateResponse>()
                {
                    Message = "RoleName Does Not Exist",
                    Status = ResponseStatus.Failed
                };
            }

            var result = await UserManager.CreateAsync(userContact, staffDto.HashedPassword);

            if (result.Succeeded is false)
            {
                return new ServiceResponseModel<CreateResponse>()
                {
                    Message = "Error Creating User:" + result.Errors.Select(c => c.Description).First(),
                    Status = ResponseStatus.Failed
                };
            }
            else
            {
                Staff staff = new Staff()
                {
                    Id = userContact.Id,
                    FirstName = staffDto.FirstName,
                    LastName = staffDto.LastName,
                    UserName = staffDto.UserName,
                    PhoneNumber = staffDto.PhoneNumber,
                    IdNumber = IdNumber,
                    RestaurantId = staffDto.RestaurantId,
                    RevenueCenterId = staffDto.RevenueCenterId,
                    RoleName = staffDto.RoleName,
                    //HashedPassword =  staffDto.FirstName.ToLower() + staffDto.LastName.ToLower(),
                    IsActive = true,
                    UserId = userContact.Id,
                    Email = staffDto.Email,
                    ItemPreparationAreaId = staffDto.ItemPreparationAreaId,
                    RoleId = staffDto.RoleId,
                    Driver = staffDto.Driver
                    //IsStaff = true,

                };

                if (staffDto.HashedPassword != staffDto.ConfirmPassword)
                {
                    return new ServiceResponseModel<CreateResponse>()
                    {
                        Message = "Passwords Do Not Match",
                        Status = ResponseStatus.Failed
                    };
                }

                var createStaff = await _repositoryManager.Staff.AddStaff(staff, trackChanges);

                if (createStaff is null)
                {
                    return new ServiceResponseModel<CreateResponse>()
                    {
                        Message = "Failed to Create Staff",
                        Status = ResponseStatus.Failed
                    };
                }
                else
                {
                    return new ServiceResponseModel<CreateResponse>()
                    {
                        Data = new CreateResponse()
                        {
                            IdNumber = createStaff.Data.IdNumber,
                            UserName = createStaff.Data.UserName
                        },
                        Message = "Staff Created Successfully",
                        Status = ResponseStatus.Success
                    };
                }
            }

        }

        public async Task<ServiceResponseModel<CustomerResponse>> CreateCustomer(AddCustomerDto staffDto, bool trackChanges)
        {

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(staffDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<CustomerResponse>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (staffDto.Email != null)
            {
                var user = await UserManager.FindByEmailAsync(staffDto.Email);

                if (user != null)
                {
                    return new ServiceResponseModel<CustomerResponse>()
                    {
                        Message = "Email Already In Use",
                        Status = ResponseStatus.Failed
                    };
                }
            }


            var phoneCheck = await _repositoryManager.Customer.ListAllCustomer(trackChanges)
                                .FirstOrDefaultAsync(c => c.PhoneNumber == staffDto.PhoneNumber && c.RestaurantId == staffDto.RestaurantId);

            if (phoneCheck != null)
            {
                return new ServiceResponseModel<CustomerResponse>()
                {
                    Message = "Phone Number already in use",
                    Status = ResponseStatus.Failed
                };
            }

            var userCheck = await _repositoryManager.Customer.ListAllCustomer(trackChanges)
                                .FirstOrDefaultAsync(c => c.UserName == staffDto.UserName);
            if (userCheck != null)
            {
                return new ServiceResponseModel<CustomerResponse>()
                {
                    Message = "UserName Already In Use",
                    Status = ResponseStatus.Failed
                };
            }

            if (staffDto.HashedPassword != staffDto.ConfirmPassword)
            {
                return new ServiceResponseModel<CustomerResponse>()
                {
                    Message = "Passwords Do Not Match",
                    Status = ResponseStatus.Failed
                };
            }


            var userContact = new BaseUser()
            {
                HashedPassword = staffDto.HashedPassword,
                UserType = UserType.Customer,
                FirstName = staffDto.FirstName,
                LastName = staffDto.LastName,
                UserName = staffDto.UserName,
                Email = staffDto.Email,
                RoleName = Roles.Customer,
                
            };

            var result = await UserManager.CreateAsync(userContact, staffDto.HashedPassword);

            if (result.Succeeded is false)
            {
                return new ServiceResponseModel<CustomerResponse>()
                {
                    Message = "Error Creating User:" + result.Errors.Select(c => c.Description).First(),
                    Status = ResponseStatus.Failed
                };
            }
            else
            {
                Customer customer = new ()
                {
                    Id = userContact.Id,
                    FirstName = staffDto.FirstName,
                    LastName = staffDto.LastName,
                    UserName = staffDto.UserName,
                    PhoneNumber = staffDto.PhoneNumber,
                    RestaurantId = staffDto.RestaurantId,
                    IsActive = true,
                    UserId = userContact.Id,
                    Email = staffDto.Email,
                    SourceId = staffDto.SourceId

                };


                var createCustomer = await _repositoryManager.Customer.AddCustomer(customer, trackChanges);

                if (createCustomer.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<CustomerResponse>()
                    {
                        Message = "Failed to Create Customer",
                        Status = ResponseStatus.Failed
                    };
                }
                else
                {
                    return new ServiceResponseModel<CustomerResponse>()
                    {
                        Data = new CustomerResponse()
                        {
                            Id = createCustomer.Data.Id,
                            Email = createCustomer.Data.Email,
                            UserName = createCustomer.Data.UserName
                        },
                        Message = "Customer Created Successfully",
                        Status = ResponseStatus.Success
                    };
                }
            }

        }


        public async Task<ServiceResponseModel<CustomerResponse>> CreateCustomerOrder(AddCustomerOrderDto staffDto, bool trackChanges)
        {

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(staffDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<CustomerResponse>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

                // var user = await UserManager.FindByEmailAsync(staffDto.Email);

                var phoneCheck = await _repositoryManager.Customer.ListAllCustomer(trackChanges)
                                .FirstOrDefaultAsync(c => c.PhoneNumber == staffDto.PhoneNumber && c.RestaurantId == staffDto.RestaurantId);

                //  var userCheck = await _repositoryManager.Customer.ListAllCustomer(trackChanges)
                //                 .FirstOrDefaultAsync(c => c.UserName == staffDto.UserName);
                if (phoneCheck != null )
                {
                   return new ServiceResponseModel<CustomerResponse>()
                    {
                        Data = new CustomerResponse()
                        {
                            Id = phoneCheck.Id,
                            Email = phoneCheck.Email,
                            UserName = phoneCheck.UserName
                        },
                        Message = "Customer Created Successfully",
                        Status = ResponseStatus.Success
                    };
                }


            var userContact = new BaseUser()
            {
                HashedPassword = staffDto.PhoneNumber,
                UserType = UserType.Customer,
                FirstName = staffDto.FirstName,
                LastName = staffDto.LastName,
                UserName = staffDto.PhoneNumber,
                Email = staffDto.Email,
                RoleName = Roles.Customer,
                
            };

            var result = await UserManager.CreateAsync(userContact, staffDto.PhoneNumber);

            if (result.Succeeded is false)
            {
                return new ServiceResponseModel<CustomerResponse>()
                {
                    Message = "Error Creating User:" + result.Errors.Select(c => c.Description).First(),
                    Status = ResponseStatus.Failed
                };
            }
            else
            {
                Customer customer = new ()
                {
                    Id = userContact.Id,
                    FirstName = staffDto.FirstName,
                    LastName = staffDto.LastName,
                    UserName = staffDto.Email,
                    PhoneNumber = staffDto.PhoneNumber,
                    RestaurantId = staffDto.RestaurantId,
                    IsActive = true,
                    UserId = userContact.Id,
                    Email = staffDto.Email,
                    SourceId = staffDto.SourceId

                };


                var createCustomer = await _repositoryManager.Customer.AddCustomer(customer, trackChanges);

                if (createCustomer.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<CustomerResponse>()
                    {
                        Message = "Failed to Create Customer",
                        Status = ResponseStatus.Failed
                    };
                }
                else
                {
                    return new ServiceResponseModel<CustomerResponse>()
                    {
                        Data = new CustomerResponse()
                        {
                            Id = createCustomer.Data.Id,
                            Email = createCustomer.Data.Email,
                            UserName = createCustomer.Data.UserName
                        },
                        Message = "Customer Created Successfully",
                        Status = ResponseStatus.Success
                    };
                }
            }

        }

        // private async Task<ServiceResponseModel<GetStaffDto>> BulkStaff(List<AddStaffDto> model, string restaurantId, bool trackChanges)
        // {
        //     if (model == null)
        //     { 
        //         return new ServiceResponseModel<GetStaffDto> ()
        //         {
        //             Message = "Failed",
        //             Status = ResponseStatus.Failed

        //         };
        //     }
           

        //     var staff = mapper.Map<List<Staff>>(model);

        //     //var staffToAdd = 

        //     staff.ForEach(c => 
        //     {
        //         c.RestaurantId = restaurantId;
        //     });

        //     var upload =  await _repositoryManager.Staff.AddMultiStaff(staff, trackChanges);

        //     return new ServiceResponseModel<GetStaffDto> ()
        //     {
        //         Message = upload.Message,
        //         Status = upload.Status

        //     };
        // }

        public async Task<ServiceResponseModel<string>> BulkUploadStaff (BulkUploadStaffDto model, bool trackChanges)
        {
            
            if (model.FormFile == null)
            {
                return new ServiceResponseModel<string>()
                {
                    Status = ResponseStatus.BadRequest,
                    Message = "File not found"
                };
            }

            var res = await _repositoryManager.Restaurant.GetRestaurant(model.RestaurantId, trackChanges);
            if (res.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<string>()
                {
                    Status = ResponseStatus.NotFound,
                    Message = "Restaurant not found"
                };
            }

            var entityProcess = ExcelUtil.ProcessFile<AddStaffDto>(model.FormFile);

            var result = await CreateMultiStaff(entityProcess, model.RestaurantId, trackChanges);

            if (result.Status == ResponseStatus.Success)
            {
                 return new ServiceResponseModel<string>()
                {   
                    Data = $"{entityProcess.Count} Staff Uploaded Successfully",
                    //Message = "Restaurant not found",
                    Status = ResponseStatus.Success,
                    
                };
            }

            return new ServiceResponseModel<string>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Failed to Upload Staff" 
                };

        }


        public async Task<ServiceResponseModel<CreateResponse>> CreateMultiStaff(List<AddStaffDto> staffDto, string restaurantId, bool trackChanges)
        {

            var staffToAdd = new List<Staff> ();

            foreach (var staff in staffDto)
            {
                if (staff.Email is not null)
                {
                    var user = await UserManager.FindByEmailAsync(staff.Email);

                    if (user is not null)
                    {
                        return new ServiceResponseModel<CreateResponse>()
                        {
                            Message = "Email Already In Use",
                            Status = ResponseStatus.Failed
                        };
                    }
                }
                

                var phoneCheck = await UserManager.Users.AnyAsync(c => c.PhoneNumber == staff.PhoneNumber);
                if (phoneCheck is true)
                {
                    return new ServiceResponseModel<CreateResponse>()
                    {
                        Message = "Phone Number already in use",
                        Status = ResponseStatus.Failed
                    };
                }

                var userCheck = await UserManager.Users.AnyAsync(c => c.UserName == staff.UserName);
                if (userCheck is true)
                {
                    return new ServiceResponseModel<CreateResponse>()
                    {
                        Message = "UserName Already In Use",
                        Status = ResponseStatus.Failed
                    };
                }
                
                var restaurant = await _repositoryManager.Restaurant.GetRestaurant(staff.RestaurantId, trackChanges);
                if (restaurant.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<CreateResponse>()
                    {
                        Message = "Restaurant Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var role = await _repositoryManager.Role.GetUserRole(staff.RoleId, trackChanges);

                if(role.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<CreateResponse>()
                    {
                        Status = ResponseStatus.Failed,
                        Message = "Role does not exist."
                    };
                }

                var increment = _repositoryManager.Staff.ListAllStaff(trackChanges)
                .Where(c => c.RestaurantId == staff.RestaurantId)
                .Count();

                incrementNumber:
                increment++;

                var IdNumber =  restaurant.Data.Code + string.Format("{0:000}", increment);

                var checkResult = await _repositoryManager.Staff.ListAllStaff(trackChanges)
                .FirstOrDefaultAsync(c => c.IdNumber == IdNumber) == null;

                if (checkResult is false)
                {
                    goto incrementNumber;
                }

                var dictionary =  HashUtility.GenerateHash(staff.HashedPin);

                var userContact = new BaseUser()
                {
                    RoleName = staff.RoleName,
                    HashedPassword = staff.HashedPassword,
                    HashedPin = staff.HashedPin,
                    UserType = UserType.Staff,
                    FirstName = staff.FirstName,
                    LastName = staff.LastName,
                    UserName = staff.UserName,
                    Email = staff.Email,
                    EncryptPin = dictionary["Hash"],
                    Salt = dictionary["Salt"],
                };

                if (await RoleManager.FindByNameAsync(staff.RoleName) == null)
                {
                    return new ServiceResponseModel<CreateResponse>()
                    {
                        Message = "RoleName Does Not Exist",
                        Status = ResponseStatus.Failed
                    };
                }

                var result = await UserManager.CreateAsync(userContact, staff.HashedPassword);

                if (result.Succeeded is false)
                {
                    return new ServiceResponseModel<CreateResponse>()
                    {
                        Message = "Error Creating User:" + result.Errors.Select(c => c.Description).First(),
                        Status = ResponseStatus.Failed
                    };
                }
                else
                {
                    Staff staffs = new Staff()
                    {
                        Id = userContact.Id,
                        FirstName = staff.FirstName,
                        LastName = staff.LastName,
                        UserName = staff.UserName,
                        PhoneNumber = staff.PhoneNumber,
                        IdNumber = IdNumber,
                        RestaurantId = staff.RestaurantId,
                        RevenueCenterId = staff.RevenueCenterId,
                        RoleName = staff.RoleName,
                        //HashedPassword =  staffDto.FirstName.ToLower() + staffDto.LastName.ToLower(),
                        IsActive = true,
                        UserId = userContact.Id,
                        Email = staff.Email,
                        ItemPreparationAreaId = staff.ItemPreparationAreaId,
                        RoleId = staff.RoleId
                        //IsStaff = true,

                    };

                    if (staff.HashedPassword != staff.ConfirmPassword)
                    {
                        return new ServiceResponseModel<CreateResponse>()
                        {
                            Message = "Passwords Do Not Match",
                            Status = ResponseStatus.Failed
                        };
                    }
                }

            }

            var addResult = await _repositoryManager.Staff.AddMultiStaff(staffToAdd, trackChanges);
            if(addResult.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<CreateResponse>()
                        {
                            Message = "Staff Created Successfully",
                            Status = ResponseStatus.Success
                        };

            }
            
            else
            {
                return new ServiceResponseModel<CreateResponse>()
                        {
                            Message = "Failed to Create Staff, An Error Occurred",
                            Status = ResponseStatus.Failed
                        };
            }

                        


        }


        // public async Task<ServiceResponseModel<CreateResponse>> CreateStaff(AddStaffDto staffDto, bool trackChanges)
        // {
        //     if ( staffDto.Email is not null)
        //     {
        //         var user = await UserManager.FindByEmailAsync(staffDto.Email);

        //         if (user is not null)
        //         {
        //             return new ServiceResponseModel<CreateResponse>()
        //             {
        //                 Message = "Email Already In Use",
        //                 Status = ResponseStatus.Failed
        //             };
        //         }
        //     }
            

        //     var phoneCheck = await UserManager.Users.Where(x => x.RoleName != "Admin" || x.RoleName != "Manager" || x.RoleName != "Supervisor").AnyAsync(c => c.PhoneNumber == staffDto.PhoneNumber);
        //     if (phoneCheck is true)
        //     {
        //         return new ServiceResponseModel<CreateResponse>()
        //         {
        //             Message = "Phone Number already in use",
        //             Status = ResponseStatus.Failed
        //         };
        //     }

        //     // var userCheck = await UserManager.Users.Where(x => x.RoleName != "Admin").AnyAsync(c => c.UserName == staffDto.UserName);
        //     // if (userCheck is true)
        //     // {
        //     //     return new ServiceResponseModel<CreateResponse>()
        //     //     {
        //     //         Message = "UserName Already Exists",
        //     //         Status = ResponseStatus.Failed
        //     //     };
        //     // }

        //     var IdNumber = await GenerateIdNumber();

        //     var restaurant = await _repositoryManager.Restaurant.GetRestaurant(staffDto.RestaurantId, trackChanges);
        //     if (restaurant.Status == ResponseStatus.NotFound)
        //     {
        //         return new ServiceResponseModel<CreateResponse>()
        //         {
        //             Message = "Restaurant Does Not Exist",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

        //     var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(staffDto.RevenueCenterId, trackChanges);
        //     if (revenueCenter.Status == ResponseStatus.NotFound)
        //     {
        //         return new ServiceResponseModel<CreateResponse>()
        //         {
        //             Message = "RevenueCenter Does Not Exist",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

        //     var userContact = new BaseUser()
        //     {

        //         RoleName = staffDto.RoleName,
        //         HashedPassword = "foodease@123",
        //         HashedPin = staffDto.HashedPin,
        //         UserType = UserType.Staff,
        //         FirstName = staffDto.FirstName,
        //         LastName = staffDto.LastName,
        //         UserName = IdNumber,
        //         Email = staffDto.Email,

        //     };

        //     if (await RoleManager.FindByNameAsync(staffDto.RoleName) == null)
        //     {
        //         return new ServiceResponseModel<CreateResponse>()
        //         {
        //             Message = "RoleName Does Not Exist",
        //             Status = ResponseStatus.Failed
        //         };
        //     }

        //     var result = await UserManager.CreateAsync(userContact, staffDto.HashedPin);

        //     if (result.Succeeded is false)
        //     {
        //         return new ServiceResponseModel<CreateResponse>()
        //         {
        //             Message = "Error Creating User:" + result.Errors.Select(c => c.Description).First(),
        //             Status = ResponseStatus.Failed
        //         };
        //     }
        //     else
        //     {
        //         Staff staff = new Staff()
        //         {
        //             Id = userContact.Id,
        //             FirstName = staffDto.FirstName,
        //             LastName = staffDto.LastName,
        //             PhoneNumber = staffDto.PhoneNumber,
        //             IdNumber = IdNumber,
        //             RestaurantId = staffDto.RestaurantId,
        //             RevenueCenterId = staffDto.RevenueCenterId,
        //             RoleName = staffDto.RoleName,
        //             //HashedPassword =  staffDto.FirstName.ToLower() + staffDto.LastName.ToLower(),
        //             IsActive = true,
        //             UserId = userContact.Id,
        //             Email = staffDto.Email,
        //             //ItemPreparationAreaId = staffDto.ItemPreparationAreaId
        //             //IsStaff = true,

        //         };

        //         var createStaff = await _repositoryManager.Staff.AddStaff(staff, trackChanges);

        //         if (createStaff is null)
        //         {
        //             return new ServiceResponseModel<CreateResponse>()
        //             {
        //                 Message = "Failed to Create Staff",
        //                 Status = ResponseStatus.Failed
        //             };
        //         }
        //         else
        //         {
        //             return new ServiceResponseModel<CreateResponse>()
        //             {
        //                 Data = new CreateResponse()
        //                 {
        //                     IdNumber = createStaff.Data.IdNumber
        //                 },
        //                 Message = "Staff Created Successfully",
        //                 Status = ResponseStatus.Success
        //             };
        //         }
        //     }

        // }



        public async Task<ServiceResponseModel<AuthResponse>> GenerateToken(BaseUser staff, RefreshToken existingRefreshToken, string sessionId, string restaurantId)
        {
            var user = await UserManager.FindByIdAsync(staff.Id);

            var key = Encoding.ASCII.GetBytes(_jwt.SigningKey);
            var tokenHandler = new JwtSecurityTokenHandler();

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.FirstName + " " + user.LastName),
                new Claim(ClaimTypes.Role, user.RoleName),
                new Claim("userName", user.UserName)
            };

            var role = await RoleManager.Roles.FirstOrDefaultAsync(c => c.Name == user.RoleName);

            var roleClaims = await RoleManager.GetClaimsAsync(role);

            if (roleClaims?.Count > 0)
            {
                claims.AddRange(roleClaims.Select(claim => new Claim(ClaimTypes.Role, claim.Value)));
            }

            var token = CreateToken(claims);
            var createdToken = tokenHandler.CreateToken(token);
            var refreshToken = GenerateRefreshToken();

            _ = int.TryParse(_jwt.RefreshTokenValidityInDays, out int refreshTokenValidityInDays);

            user.RefreshTokenKey = refreshToken;
            user.RefreshTokenExpirytime = DateTime.UtcNow.AddDays(refreshTokenValidityInDays);

            var update = await UserManager.UpdateAsync(user);

            var response = new AuthResponse()
            {
                ExpiresAt = createdToken.ValidTo,
                Id = user.Id,
                RestaurantId = restaurantId,
                Token = tokenHandler.WriteToken(createdToken),
                RefreshToken = refreshToken,
                RoleName = role.Name, 
                SessionId = sessionId
            };

            return new ServiceResponseModel<AuthResponse>()
            {
                Data = response,
                Message = "",
                Status = ResponseStatus.Success
            };
        }

        private SecurityTokenDescriptor CreateToken(List<Claim> authClaims)
        {
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SigningKey));
            _ = int.TryParse(_jwt.TokenValidityInMinutes, out int tokenValidityInMinutes);

            var jwtToken = new SecurityTokenDescriptor()
            {
                Audience = _jwt.Audience,
                Issuer = _jwt.Issuer,
                Subject = new ClaimsIdentity(authClaims),
                Expires = DateTime.Now.AddMinutes(tokenValidityInMinutes),
                IssuedAt = DateTime.UtcNow,
                SigningCredentials = new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256Signature)
            };

            return jwtToken;
        }

        private static string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private async Task<string> GenerateIdNumber()
        {
            string pattern = @"^[1-9]{6}";

        Generate:
            var xeger = new Xeger(pattern);
            var code = xeger.Generate();
            if (await _repositoryManager.Order.CodeExists(code) is not null)
            {
                goto Generate;
            }

            return code;
        }

        // private string GenerateIdNumber()
        // {
        //     var generator = RandomNumberGenerator.Create();
        //     var tokenData = new byte[6];
        //     generator.GetBytes(tokenData);
        //     var token = BitConverter.ToInt32(tokenData, 0) % 1000000;

        //     return token.ToString("D6");
        // }


        public async ValueTask<ServiceResponseModel<AuthResponse>> Login(AdminLoginRequest request)
        {

            var user = await UserManager.FindByNameAsync(request.UserName);
            if (user is null)
            {
                var userIDToCheck = $"{request.UserName}";

                user = await UserManager.FindByNameAsync(userIDToCheck);

                if (user is null)
                {
                    return new ServiceResponseModel<AuthResponse>()
                    {
                        Message = "UserName is Incorrect",
                        Status = ResponseStatus.Failed
                    };
                }
            }

            if (user is null)
            {
                return new ServiceResponseModel<AuthResponse>()
                {
                    Message = "User Cannot be Found",
                    Status = ResponseStatus.NotFound
                };
            }

            var staff = await _repositoryManager.Staff.GetStaff(user.Id, true);
            if (staff.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<AuthResponse>()
                {
                    Message = "User Cannot be Found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (user.IsActive == false)
            {
                return new ServiceResponseModel<AuthResponse>()
                {
                    Message = "Unable to Login, User account Disabled",
                    Status = ResponseStatus.Failed
                };
            }
            //(user.HashedPin == request.Password)

            if (await UserManager.CheckPasswordAsync(user, request.Password) == true)
            {
                var token = await GenerateToken(user, null, null, staff.Data.RestaurantId);

                return token;

            }
            else
            {
                return new ServiceResponseModel<AuthResponse>()
                {
                    Message = "Password Is Incorrect",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async ValueTask<ServiceResponseModel<AuthResponse>> StaffLogin(LoginRequestModel request)
        {
            // var user = await UserManager.FindByNameAsync(request.IdNumber);
            // if (user is null)
            // {
            //     var userIDToCheck = $"{request.IdNumber}";

            //     user = await UserManager.FindByNameAsync(userIDToCheck);

            //     if (user is null)
            //     {
            //         return new ServiceResponseModel<AuthResponse>()
            //         {
            //             Message = "User/Id Number Does Not Exist",
            //             Status = ResponseStatus.NotFound
            //         };
            //     }
            // }

            // if (user is null)
            // {
            //     return new ServiceResponseModel<AuthResponse>()
            //     {
            //         Message = "User Cannot be Found",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            // if (user.IsActive == false)
            // {
            //     return new ServiceResponseModel<AuthResponse>()
            //     {
            //         Message = "User account Disabled",
            //         Status = ResponseStatus.NotFound
            //     };
            // }


             var staff = await _repositoryManager.Staff.GetStaffByIDNumber(request.IdNumber, false);
                if (staff.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<AuthResponse>()
                    {
                        Message = "Staff With this IdNumber Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                if (staff.Data.IsActive == false)
                {
                    return new ServiceResponseModel<AuthResponse>()
                    {
                        Message = "User account Disabled",
                        Status = ResponseStatus.NotFound
                    };
                }
                var user = await UserManager.FindByIdAsync(staff.Data.Id);
                // {
                //     return new ServiceResponseModel<AuthResponse>()
                //     {
                //         Message = "User Cannot be Found",
                //         Status = ResponseStatus.NotFound
                //     };
                // }


            string sessionId = null; 
            var existingSession = _repositoryManager.Session.ListAllSession(true)
            .Where(c => c.Status == SessionStatus.Open.ToString() || c.Status == SessionStatus.Draft.ToString())
            .OrderByDescending(c => c.DateCreated)
            .FirstOrDefault(c => c.UserId == staff.Data.Id);

            if(existingSession is null )
            {
                var session = new Session()
                {
                    UserId = staff.Data.Id,
                    RestaurantId = staff.Data.RestaurantId,
                    RevenueCenterId = staff.Data.RevenueCenterId,
                    Status = SessionStatus.Open.ToString(),
                    ClosedById = null
                };

                var createResult = await _repositoryManager.Session
                .AddSession(session, true);

                if (createResult.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<AuthResponse>()
                    {
                        Message = "Unable to start Session, Please try again",
                        Status = ResponseStatus.NotFound
                    };
                }

                sessionId = session.Id;
            }
            else
            {
                    var dateStart = existingSession.DateCreated.Date + new TimeSpan(6, 00, 00);
                    var dateLimit = dateStart + new TimeSpan(23, 59, 59);
                    sessionId = existingSession.Id;

                    if (DateTime.UtcNow > dateLimit)
                    {
                        return new ServiceResponseModel<AuthResponse>()
                        {
                            Message = "A Previous Session is yet to be closed, Please contact admin",
                            Status = ResponseStatus.Failed
                        };
                    }

                    if (existingSession.Status ==  SessionStatus.Draft.ToString())
                    {
                        return new ServiceResponseModel<AuthResponse>()
                        {
                            Message = "A Previous Session is yet to be closed, Please contact admin",
                            Status = ResponseStatus.Failed
                        };
                        
                    }

            }

            

            //(await UserManager.CheckPasswordAsync(user, request.HashedPin) == true)
            if (user.HashedPin == request.HashedPin)
            {
                var token = await GenerateToken(user, null, sessionId, staff.Data.RestaurantId);

                return token;

            }
            else
            {
                return new ServiceResponseModel<AuthResponse>()
                {
                    Message = "Pin Is Incorrect",
                    Status = ResponseStatus.NotFound
                };
            }
        }

        public async ValueTask<ServiceResponseModel<AuthResponse>> NoSessionLogin(LoginRequestModel request)
        {

             var staff = await _repositoryManager.Staff.GetStaffByIDNumber(request.IdNumber, false);
                if (staff.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<AuthResponse>()
                    {
                        Message = "Staff With this IdNumber Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                if (staff.Data.IsActive == false)
                {
                    return new ServiceResponseModel<AuthResponse>()
                    {
                        Message = "User account Disabled",
                        Status = ResponseStatus.NotFound
                    };
                }
                var user = await UserManager.FindByIdAsync(staff.Data.Id);


            string sessionId = null; 
            var existingSession = _repositoryManager.Session.ListAllSession(true)
            .Where(c => c.Status == SessionStatus.Open.ToString() || c.Status == SessionStatus.Draft.ToString())
            .OrderByDescending(c => c.DateCreated)
            .FirstOrDefault(c => c.UserId == staff.Data.Id);

            if(existingSession is null )
            {
                var session = new Session()
                {
                    UserId = staff.Data.Id,
                    RestaurantId = staff.Data.RestaurantId,
                    RevenueCenterId = staff.Data.RevenueCenterId,
                    Status = SessionStatus.Open.ToString(),
                    ClosedById = null
                };

                var createResult = await _repositoryManager.Session
                .AddSession(session, true);

                if (createResult.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<AuthResponse>()
                    {
                        Message = "Unable to start Session, Please try again",
                        Status = ResponseStatus.NotFound
                    };
                }

                sessionId = session.Id;
            }
            // else
            // {
            //         var dateStart = existingSession.DateCreated.Date + new TimeSpan(6, 00, 00);
            //         var dateLimit = dateStart + new TimeSpan(23, 59, 59);
            //         sessionId = existingSession.Id;

            //         if (DateTime.UtcNow > dateLimit)
            //         {
            //             return new ServiceResponseModel<AuthResponse>()
            //             {
            //                 Message = "A Previous Session is yet to be closed, Please contact admin",
            //                 Status = ResponseStatus.Failed
            //             };
            //         }

            //         if (existingSession.Status ==  SessionStatus.Draft.ToString())
            //         {
            //             return new ServiceResponseModel<AuthResponse>()
            //             {
            //                 Message = "A Previous Session is yet to be closed, Please contact admin",
            //                 Status = ResponseStatus.Failed
            //             };
                        
            //         }

            // }

            

            //(await UserManager.CheckPasswordAsync(user, request.HashedPin) == true)
            if (user.HashedPin == request.HashedPin)
            {
                var token = await GenerateToken(user, null, sessionId, staff.Data.RestaurantId);

                return token;

            }
            else
            {
                return new ServiceResponseModel<AuthResponse>()
                {
                    Message = "Pin Is Incorrect",
                    Status = ResponseStatus.NotFound
                };
            }
        }

        public async ValueTask<ServiceResponseModel<AuthResponse>> CustomerLogin(CustomerLoginRequest request)
        {

            var customer = await _repositoryManager.Customer.GetCustomerByEmail(request.Email, false);
            if (customer.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<AuthResponse>()
                {
                    Message = $"User With this Email {request.Email} Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (customer.Data.IsActive == false)
            {
                return new ServiceResponseModel<AuthResponse>()
                {
                    Message = "User account Disabled",
                    Status = ResponseStatus.NotFound
                };
            }

            var user = await UserManager.FindByIdAsync(customer.Data.Id);
            if (user is null)
            {
                return new ServiceResponseModel<AuthResponse>()
                {
                    Message = "User Cannot be Found",
                    Status = ResponseStatus.NotFound
                };
            }



            if (await UserManager.CheckPasswordAsync(user, request.Password) == true)
            {
                var token = await GenerateToken(user, null, null, customer.Data.RestaurantId);

                return token;

            }
            else
            {
                return new ServiceResponseModel<AuthResponse>()
                {
                    Message = "Password Is Incorrect",
                    Status = ResponseStatus.Failed
                };
            }
        }

        //public async ValueTask<ServiceResponseModel<AuthResponse>> Login(LoginRequestModel request, UserType userType, bool trackChanges)
        //{

        //    var user = await _repositoryManager.User.Login(request, userType, trackChanges);


        //    if (user is null)
        //    {
        //        return new ServiceResponseModel<AuthResponse>()
        //        {
        //            Message = $"No User with IdNumber {request.IdNumber}",
        //            Status = ResponseStatus.Failed
        //        };
        //    }


        //    if (await UserManager.CheckPasswordAsync(user, request.HashedPin) == true)
        //    {
        //        return new ServiceResponseModel<AuthResponse>()
        //        {
        //            Data = await GenerateToken(user, null),
        //            Message = "Login Successful",
        //            Status = ResponseStatus.Success
        //        };
        //    }

        //        return new ServiceResponseModel<AuthResponse>()
        //        {
        //            Message = $"Login failed for user {request.IdNumber}",
        //            Status = ResponseStatus.Failed
        //        };


        //}

        public async Task<BaseUser> GetUserById(string userId, bool trackChanges)
        {
                var userObject = await _repositoryManager.User.GetUserById(userId, trackChanges);

                if (userObject is null)
                    return null;

                return userObject;
           
        }

        public async ValueTask<ServiceResponseModel<AuthResponse>> ApiToken(string userId, bool trackChanges)
        {
            var user = await GetUserById(userId, trackChanges);
            if (user is null)
            {
                return new ServiceResponseModel<AuthResponse>
                {
                    Message = " User Not Found",
                    Status = ResponseStatus.NotFound
                };
            }
           var result = await GenerateBearerToken(user);
           if (result is null)
           {
                return new ServiceResponseModel<AuthResponse>
                {
                    Message = "Failed To Generate Token",
                    Status = ResponseStatus.Failed
                };
           }

           return new ServiceResponseModel<AuthResponse>
           {
              Data = result,
              Message = "Token Generated",
              Status = ResponseStatus.Success
           };
        }

        public async Task<AuthResponse> GenerateBearerToken(BaseUser user, DateTime? expiry = default)
        {
            if (expiry is null)
            {
                expiry = DateTime.UtcNow.AddDays(366);
            }

            var key = Encoding.ASCII.GetBytes(_jwt.SigningKey);

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.FirstName + " " + user.LastName),
                new Claim(ClaimTypes.Role, user.RoleName),
                new Claim("userName", user.UserName)
            };

            var role = await RoleManager.Roles.FirstOrDefaultAsync(c => c.Name == user.RoleName);

            var roleClaims = await RoleManager.GetClaimsAsync(role);

            if (roleClaims?.Count > 0)
            {
                claims.AddRange(roleClaims.Select(claim => new Claim(ClaimTypes.Role, claim.Value)));
            }

            var jwtToken = new SecurityTokenDescriptor()
            {
                Audience = _jwt.Audience,
                Issuer = _jwt.Issuer,
                Subject = new ClaimsIdentity(claims),
                Expires = expiry,
                IssuedAt = DateTime.UtcNow,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(jwtToken);

            return new AuthResponse()
            {
                ExpiresAt = token.ValidTo,
                Token = tokenHandler.WriteToken(token),
                Id = user.Id,
                RoleName = role.Name, 
            };
        }

        public async Task<ServiceResponseModel<AuthResponse>> RefreshUserToken(GenerateRefreshTokenDto model, bool trackChanges)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            var principal = GetPrincipalFromExpiredToken(model.CurrentJWT);
            if (principal == null)
            {
                return new ServiceResponseModel<AuthResponse>()
                {
                    Message = "Invalid Token",
                    Status = ResponseStatus.Failed
                };
            }


            var staff = await UserManager.FindByIdAsync(principal.FindFirstValue(ClaimTypes.NameIdentifier));

            if (staff == null || staff.RefreshTokenKey != model.RefreshToken || staff.RefreshTokenExpirytime <= DateTime.Now)
            {
                return new ServiceResponseModel<AuthResponse>()
                {
                    Message = "Invalid Access Token or Refresh Token",
                    Status = ResponseStatus.Failed
                };
            }

            var newAccessToken = CreateToken(principal.Claims.ToList());
            var createdToken = tokenHandler.CreateToken(newAccessToken);

            var newRefreshToken = GenerateRefreshToken();

            staff.RefreshTokenKey = newRefreshToken;
            await UserManager.UpdateAsync(staff);
            var staffUser = await _repositoryManager.Staff.GetStaff(staff.Id, trackChanges);


            var response = new AuthResponse()
            {
                ExpiresAt = createdToken.ValidTo,
                Id = staff.Id,
                RefreshToken = newRefreshToken,
                Token = tokenHandler.WriteToken(createdToken),
                RoleName = Roles.Staff,
            };

            return new ServiceResponseModel<AuthResponse>()
            {
                Data = response,
                Message = "Token Refreshed",
                Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<bool>> RevokeUserToken(string IdNumber)
        {
            var staff = await UserManager.FindByIdAsync(IdNumber);

            if (staff is null)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Staff Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            staff.RefreshTokenKey = null;

            var updateResult = await UserManager.UpdateAsync(staff);

            if (updateResult.Succeeded)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Failed",
                    Status = ResponseStatus.Failed
                };
            }


        }

        private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SigningKey)),
                ValidateLifetime = false
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken)
            {
                return null;
            }
            else if (!jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                return null;
            }

            return principal;
        }

        public async Task<ServiceResponseModel<GetUserDto>> ChangePin(string idNumber, ResetPin model)
        {
            var staff = await _repositoryManager.Staff.GetStaffByIDNumber(idNumber, false);
            if (staff.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "Staff Does Not Exist",
                    Status = ResponseStatus.NotFound
                };

            }

            var user = await UserManager.FindByIdAsync(staff.Data.Id);
            if (user is null)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "Staff Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (model.OldPin != user.HashedPin)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "Old Pin Incorrect",
                    Status = ResponseStatus.NotFound
                };
            }

            user.HashedPin = model.HashedPin;


            var updateResult = await UserManager.UpdateAsync(user);
            if (updateResult is null)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "Failed to Change Staff Pin",
                    Status = ResponseStatus.NotFound
                };
            }

            return new ServiceResponseModel<GetUserDto>()
            {
                Message = "User Pin Updated Successfully",
                Status = ResponseStatus.Success
            };


        }

        public async Task<ServiceResponseModel<GetUserDto>> ResetPin(string idNumber, ChangePin model)
        {
            var staff = await _repositoryManager.Staff.GetStaffByIDNumber(idNumber, false);
            if (staff.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "Staff Does Not Exist",
                    Status = ResponseStatus.NotFound
                };

            }

            var user = await UserManager.FindByIdAsync(staff.Data.Id);
            if (user is null)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "Staff Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            user.HashedPin = model.HashedPin;


            var updateResult = await UserManager.UpdateAsync(user);
            if (updateResult is null)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "Failed to Change Staff Pin",
                    Status = ResponseStatus.NotFound
                };
            }

            return new ServiceResponseModel<GetUserDto>()
            {
                Message = "User Pin Updated Successfully",
                Status = ResponseStatus.Success
            };


        }

        public async Task<ServiceResponseModel<GetUserDto>> ResetPassword(string staffId, ResetPassword model)
        {

            var user = await UserManager.FindByIdAsync(staffId);
            if (user is null)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "User Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var token = await UserManager.GeneratePasswordResetTokenAsync(user);

            var updateResult = await UserManager.ResetPasswordAsync(user, token, model.Password);

            if (updateResult is null)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "Failed to Update Password",
                    Status = ResponseStatus.NotFound
                };
            }

            return new ServiceResponseModel<GetUserDto>()
            {
                Message = "User Password Updated Successfully",
                Status = ResponseStatus.Success
            };


        }


        public async Task<ServiceResponseModel<GetUserDto>> InitiateResetCustomerPassword(string email, CancellationToken token)
        {

            var user = await UserManager.FindByEmailAsync(email); //UserManager.FindByIdAsync(email);
            if (user is null)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = $"User with Email{email} Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var otp = await _commsService.SendOTP(email, token);
            if (otp == false)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "Failed To Send OTP, Please Try Again",
                    Status = ResponseStatus.Failed
                };
            }

            return new ServiceResponseModel<GetUserDto>()
            {
                Message = "An OTP Has Been Sent To Your Email",
                Status = ResponseStatus.Success
            };


        }

        public async Task<ServiceResponseModel<GetUserDto>> ResetCustomerPassword(string email, string OTP, ResetPassword model, CancellationToken token)
        {

            var user = await UserManager.FindByEmailAsync(email); //await UserManager.FindByIdAsync(customerId);
            if (user is null)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = $"User with Email{email} Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var verifyOTP = await _commsService.VerifyOTP(email, OTP, token);

            if(verifyOTP == false)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "Failed To Verify OTP",
                    Status = ResponseStatus.Failed
                };
            }

            var resetToken = await UserManager.GeneratePasswordResetTokenAsync(user);

            var updateResult = await UserManager.ResetPasswordAsync(user, resetToken, model.Password);

            if (updateResult is null)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "Failed to Reset Password",
                    Status = ResponseStatus.NotFound
                };
            }

            return new ServiceResponseModel<GetUserDto>()
            {
                Message = "User Password Updated Successfully",
                Status = ResponseStatus.Success
            };


        }

        public async Task<ServiceResponseModel<GetUserDto>> ChangePassword(string staffId, ChangePassword model)
        {

            var user = await UserManager.FindByIdAsync(staffId);
            if (user is null)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "User Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                var passwordCheck = await UserManager.CheckPasswordAsync(user, model.OldPassword);
                if (passwordCheck is false)
                {
                    return new ServiceResponseModel<GetUserDto>()
                    {
                        Message = "Old Password Is Incorrect",
                        Status = ResponseStatus.NotFound
                    };
                }

            }

            var updateResult = await UserManager.ChangePasswordAsync(user, model.OldPassword, model.Password);
            if (updateResult is null)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "Failed to Update Password",
                    Status = ResponseStatus.NotFound
                };
            }

            return new ServiceResponseModel<GetUserDto>()
            {
                Message = "User Password Updated Successfully",
                Status = ResponseStatus.Success
            };


        }

        public async Task<ServiceResponseModel<GetUserDto>> VerifyPin(string userId, string Pin)
        {
            var user = await UserManager.FindByIdAsync(userId);
            if (user is null)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "User Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (Pin != user.HashedPin)
            {
                return new ServiceResponseModel<GetUserDto>()
                {
                    Message = "Your Pin is Incorrect",
                    Status = ResponseStatus.NotFound
                };
            }

            return new ServiceResponseModel<GetUserDto>()
            {
                Message = "Pin Is Correct",
                Status = ResponseStatus.Success
            };

        }
    }
}

