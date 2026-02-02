using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class DiscountCodeService : IDiscountCodeService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public DiscountCodeService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        // public async Task<ServiceResponseModel<GetDiscountCodeDto>> AddDiscountCode(AddDiscountCodeDto discountCodeDto, string adminId ,bool trackChanges)
        // {
        //     var discountType = Enum.Parse<DiscountType>(discountCodeDto.DiscountType);
        //         var discountValidity = Enum.Parse<DiscountUseType>(discountCodeDto.DiscountValidity);

        //         if (discountCodeDto.ExpiryDate.Value.Date <= DateTime.Now.Date)
        //         {
        //             return new ServiceResponseModel<GetDiscountCodeDto>()
        //             {
        //                 Message = "Expiry date for discount codes must be at least one day ahead of the present day",
        //                 Status = ResponseStatus.Failed
        //             };
        //         }
        //         if (discountCodeDto.Value <= 0)
        //         {
        //             return new ServiceResponseModel<GetDiscountCodeDto>()
        //             {
        //                 Message = "Value for discount code must be greater than 0",
        //                 Status = ResponseStatus.Failed
        //             };
        //         }

        //         var existingCode = await _repositoryManager.DiscountCode.GetDiscountCodeByCode(discountCodeDto.Code, false);
        //         if(existingCode.Status == ResponseStatus.Success)
        //         {
        //             return new ServiceResponseModel<GetDiscountCodeDto>()
        //             {
        //                 Message = "Discount code is already taken",
        //                 Status = ResponseStatus.Failed
        //             };
        //         }

        //         if (discountType.Equals(DiscountType.CustomerComplementary) || discountType.Equals(DiscountType.CustomerDiscount))
        //         {

        //             if(discountValidity == DiscountUseType.MultiUse && discountCodeDto.LimitCount <= 1)
        //             {
        //                 return new ServiceResponseModel<GetDiscountCodeDto>()
        //                 {
        //                     Message = "Discount count limit must be greater than 1",
        //                     Status = ResponseStatus.Failed
        //                 };
        //             }


        //             var discountCodeToCreate = new DiscountCode()
        //             {
        //                 Value = discountCodeDto.Value,
        //                 ExpiryDate = discountCodeDto.ExpiryDate.Value,
        //                 CreatedById = adminId,
        //                 Code = discountCodeDto.Code,
        //                 DiscountType = discountType,
        //                 DiscountUseType = discountValidity,
                        
        //             };

        //         var createResult = await _repositoryManager.DiscountCode
        //         .AddDiscountCode(discountCodeToCreate, trackChanges);

        //         return new ServiceResponseModel<GetDiscountCodeDto>()
        //         {
        //         Data = mapper.Map<GetDiscountCodeDto>(createResult.Data),
        //         Message = createResult.Message,
        //         Status = createResult.Status
        //         };

        //         }
                
        //         else
        //         {
        //             return new ServiceResponseModel<GetDiscountCodeDto>()
        //             {
        //                 Message = "Invalid discount type.",
        //                 Status = ResponseStatus.Failed
        //             };
        //         }
        // }


        public async Task<ServiceResponseModel<GetDiscountCodeDto>> AddDiscountCode(AddDiscountCodeDto discountCodeDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(discountCodeDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var staff = await _repositoryManager.Staff.GetStaff(discountCodeDto.CreatedById, trackChanges);
            if (staff.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Staff Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var check = await _repositoryManager.DiscountCode.CheckValidityByCode(discountCodeDto.Code, discountCodeDto.RestaurantId, trackChanges);
            if (check.Status == ResponseStatus.Success && check.Data.IsActive == true)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Code Has Already Been Taken",
                    Status = ResponseStatus.NotFound
                };
            }


            if (discountCodeDto.DiscountUseType == DiscountUseType.Percent.ToString() && discountCodeDto.Value <= 0 )
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Value Cannot be Less Than 0",
                    Status = ResponseStatus.Failed
                };
            }

            if (discountCodeDto.DiscountUseType == DiscountUseType.Amount.ToString() && discountCodeDto.Amount <= 0 )
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Amount Cannot be Less Than 0",
                    Status = ResponseStatus.Failed
                };
            }

                    var discountCodeToCreate = new DiscountCode()
                    {
                        RestaurantId = discountCodeDto.RestaurantId, 
                        Value = discountCodeDto.Value,
                        Amount = discountCodeDto.Amount,
                        ExpiryDate = discountCodeDto.ExpiryDate.Value,
                        CreatedById = discountCodeDto.CreatedById,
                        Code = discountCodeDto.Code,
                        DiscountType = discountCodeDto.DiscountType,
                        DiscountUseType = discountCodeDto.DiscountUseType,
                        StaffName = discountCodeDto.StaffName, 
                        UseCountLimit = discountCodeDto.UseCountLimit,
                        HasUseCountLimit = discountCodeDto.HasUseCountLimit,
                        CanExpire = discountCodeDto.CanExpire,
                        ItemDiscount = discountCodeDto.ItemDiscount
                        //LimitCount = discountCodeDto.LimitCount

                    };

                var itemsToAdd = new List<DiscountItem>();

                if(discountCodeDto.ItemDiscount)
                {
                    foreach(var item in discountCodeDto.Items)
                    {
                        if (!string.IsNullOrEmpty(item.ItemId))
                        {
                            var itcheck = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);
                            if (itcheck.Status != ResponseStatus.Success)
                            {
                                return new ServiceResponseModel<GetDiscountCodeDto>()
                                {
                                    Message = "Item Not Found",
                                    Status = ResponseStatus.NotFound
                                };
                            }

                            if (!itcheck.Data.IsActive)
                            {
                                return new ServiceResponseModel<GetDiscountCodeDto>()
                                {
                                    Message = $"Item {itcheck.Data.Name} Is Inactive",
                                    Status = ResponseStatus.NotFound
                                };
                            }

                            var disc = await _repositoryManager.DiscountItem.ListItems(trackChanges)
                            .Where(c => c.DiscountCode.ExpiryDate > DateTime.UtcNow)
                            .FirstOrDefaultAsync(c => c.ItemId == item.ItemId);

                            if(disc != null)
                            {
                                return new ServiceResponseModel<GetDiscountCodeDto>()
                                {
                                    Message = $"Discount has already been applied on Item {itcheck.Data.Name}",
                                    Status = ResponseStatus.Failed
                                };
                            }

                            if(discountCodeDto.DiscountUseType == DiscountUseType.Amount.ToString() && itcheck.Data.SellingPrice <= discountCodeDto.Amount)
                            {
                                return new ServiceResponseModel<GetDiscountCodeDto>()
                                {
                                    Message = $"This Discount cannot be applied on item {itcheck.Data.Name} ",
                                    Status = ResponseStatus.Failed
                                };
                            }

                        }

                        if (!string.IsNullOrEmpty(item.ItemPackageId))
                        {
                            var itcheck = await _repositoryManager.ItemPackage.GetItemPackage(item.ItemPackageId, trackChanges);
                            if (itcheck.Status != ResponseStatus.Success)
                            {
                                return new ServiceResponseModel<GetDiscountCodeDto>()
                                {
                                    Message = "Item Package Not Found",
                                    Status = ResponseStatus.NotFound
                                };
                            }

                            if (!itcheck.Data.IsActive)
                            {
                                return new ServiceResponseModel<GetDiscountCodeDto>()
                                {
                                    Message = $"Item {itcheck.Data.Name} Is Inactive",
                                    Status = ResponseStatus.NotFound
                                };
                            }

                            var disc = await _repositoryManager.DiscountItem.ListItems(trackChanges)
                            .Where(c => c.DiscountCode.ExpiryDate > DateTime.UtcNow)
                            .FirstOrDefaultAsync(c => c.ItemPackageId == item.ItemPackageId);

                            if(disc != null)
                            {
                                return new ServiceResponseModel<GetDiscountCodeDto>()
                                {
                                    Message = $"Discount has already been applied on Item {itcheck.Data.Name}",
                                    Status = ResponseStatus.Failed
                                };
                            }

                            if(discountCodeDto.DiscountUseType == DiscountUseType.Amount.ToString() && itcheck.Data.SellingPrice <= discountCodeDto.Amount)
                            {
                                return new ServiceResponseModel<GetDiscountCodeDto>()
                                {
                                    Message = $"This Discount cannot be applied on item {itcheck.Data.Name} ",
                                    Status = ResponseStatus.Failed
                                };
                            }

                        }

                        if (!string.IsNullOrEmpty(item.ItemParentId))
                        {
                            var itcheck = await _repositoryManager.ItemParent.GetItemParent(item.ItemParentId, trackChanges);
                            if (itcheck.Status != ResponseStatus.Success)
                            {
                                return new ServiceResponseModel<GetDiscountCodeDto>()
                                {
                                    Message = "Item Parent Not Found",
                                    Status = ResponseStatus.NotFound
                                };
                            }

                            if (!itcheck.Data.IsActive)
                            {
                                return new ServiceResponseModel<GetDiscountCodeDto>()
                                {
                                    Message = $"Item {itcheck.Data.Name} Is Inactive",
                                    Status = ResponseStatus.NotFound
                                };
                            }

                            var disc = await _repositoryManager.DiscountItem.ListItems(trackChanges)
                            .Where(c => c.DiscountCode.ExpiryDate > DateTime.UtcNow)
                            .FirstOrDefaultAsync(c => c.ItemParentId == item.ItemParentId);

                            if(disc != null)
                            {
                                return new ServiceResponseModel<GetDiscountCodeDto>()
                                {
                                    Message = $"Discount has already been applied on Item {itcheck.Data.Name}",
                                    Status = ResponseStatus.Failed
                                };
                            }

                            if(discountCodeDto.DiscountUseType == DiscountUseType.Amount.ToString() && itcheck.Data.SellingPrice <= discountCodeDto.Amount)
                            {
                                return new ServiceResponseModel<GetDiscountCodeDto>()
                                {
                                    Message = $"This Discount cannot be applied on item {itcheck.Data.Name} ",
                                    Status = ResponseStatus.Failed
                                };
                            }

                        }
                        
                        
                        

                        itemsToAdd.Add(new DiscountItem
                        {
                            ItemId = item.ItemId,
                            ItemPackageId = item.ItemPackageId,
                            ItemParentId = item.ItemParentId,
                            DiscountCodeId = discountCodeToCreate.Id

                        });

                    }

                    discountCodeToCreate.Items = itemsToAdd;
                }




            var createResult = await _repositoryManager.DiscountCode
                .AddDiscountCode(discountCodeToCreate, trackChanges);

            return new ServiceResponseModel<GetDiscountCodeDto>()
            {
                Data = mapper.Map<GetDiscountCodeDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };

        }

        public async Task<ServiceResponseModel<GetDiscountCodeDto>> CheckValidityByCode(string code, string restaurantId, bool trackChanges)
        {
             var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingDiscountCode = await _repositoryManager.DiscountCode.CheckValidityByCode(code, restaurantId, trackChanges);
            if (existingDiscountCode.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Applied Discount Code Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (existingDiscountCode is null)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Applied Discount Code Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (existingDiscountCode.Data.IsActive == false)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Applied Discount Code is InActive",
                    Status = ResponseStatus.NotFound
                };
            }

            if (existingDiscountCode.Data.CanExpire == true && existingDiscountCode.Data.ExpiryDate < System.DateTime.UtcNow)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Applied Discount Code Expired",
                    Status = ResponseStatus.Failed
                };
            }

            if (existingDiscountCode.Data.IsUsed)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Applied Discount Code Is Used",
                    Status = ResponseStatus.Failed
                };
            }

            if (existingDiscountCode.Data.HasUseCountLimit == true & existingDiscountCode.Data.LimitCount >= existingDiscountCode.Data.UseCountLimit)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Applied Discount Code Has Exceeded Use Limit Count",
                    Status = ResponseStatus.Failed
                };
            }

            return new ServiceResponseModel<GetDiscountCodeDto>()
            {
                Message = "Discount Code Validated",
                Data = mapper.Map<GetDiscountCodeDto>(existingDiscountCode.Data),
                Status = ResponseStatus.Success
            };
        }


        public async Task<ServiceResponseModel<GetDiscountCodeDto>> CheckValidityById(string codeId, string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingDiscountCode = await _repositoryManager.DiscountCode.GetDiscountCode(codeId, trackChanges);
            if (existingDiscountCode.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Applied Discount Code Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (existingDiscountCode.Data.IsActive == false)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Applied Discount Code is InActive",
                    Status = ResponseStatus.NotFound
                };
            }

            if (existingDiscountCode.Data.ExpiryDate < System.DateTime.UtcNow)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Applied Discount Code Expired",
                    Status = ResponseStatus.Failed
                };
            }

            if (existingDiscountCode.Data.IsUsed)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Applied Discount Code Is Used",
                    Status = ResponseStatus.Failed
                };
            }

            if (existingDiscountCode.Data.HasUseCountLimit == true & existingDiscountCode.Data.LimitCount >= existingDiscountCode.Data.UseCountLimit)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Applied Discount Code Has Exceeded Use Limit Count",
                    Status = ResponseStatus.Failed
                };
            }

            return new ServiceResponseModel<GetDiscountCodeDto>()
            {
                Message = "Discount Code Validated",
                Data = mapper.Map<GetDiscountCodeDto>(existingDiscountCode.Data),
                Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<GetDiscountCodeDto>> SetAsUsed(string discountCode, string orderId)
        {
            var order = await _repositoryManager.Order.GetOrder(orderId, true);
            if (order.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Order Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingDiscountCode = await _repositoryManager.DiscountCode.GetDiscountCodeByCode(discountCode, true);

            if (existingDiscountCode.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "DiscountCode not found",
                    Status = ResponseStatus.NotFound 
                };
            }

            //await repository.AddAsync(new DiscountCodeOrder(discountCodeId, orderId, beforeDiscountAmount, afterDiscountAmount), token);

            existingDiscountCode.Data.IsUsed = true;
            var updateResult = await _repositoryManager.DiscountCode.UpdateDiscountCode(existingDiscountCode.Data, true);

            return new ServiceResponseModel<GetDiscountCodeDto>()
            {
                Data = mapper.Map<GetDiscountCodeDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetDiscountCodeDto>> EditDiscountCode(string code, string restaurantId, EditDiscountCodeDto model, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);

            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }



            var check = await _repositoryManager.DiscountCode.CheckValidityByCode(code, restaurantId, trackChanges);
            if (check.Status != ResponseStatus.Success )
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Code Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (check.Data.IsUsed == true)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Code Has Already Been Used",
                    Status = ResponseStatus.NotFound
                };
            }

            check.Data.Code = String.IsNullOrWhiteSpace(model.Code) ? check.Data.Code : model.Code;
            check.Data.ExpiryDate = model.ExpiryDate;
            check.Data.Value =   model.Value;
            check.Data.Amount = model.Amount;
            //check.Data.LimitCount = model.LimitCount;
            check.Data.HasUseCountLimit = model.HasUseCountLimit;
            check.Data.UseCountLimit = model.UseCountLimit;
            check.Data.CanExpire = model.CanExpire;
            check.Data.ItemDiscount = model.ItemDiscount;
            check.Data.LastModifiedDate = DateTime.UtcNow;

            var rmv = await _repositoryManager.DiscountItem.RemoveDiscountItems(check.Data.Items);

            var itemsToAdd = new List<DiscountItem>();

                foreach(var item in model.Items)
                {
                    var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, true);

                    if (existingItem.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetDiscountCodeDto>()
                        {
                            Message = "Item Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    itemsToAdd.Add(new DiscountItem()
                    {
                        DiscountCodeId = check.Data.Id,   
                        ItemId = existingItem.Data.Id,
                        ItemPackageId = item.ItemPackageId,
                        ItemParentId = item.ItemParentId
                    
                    });

                }

                check.Data.Items = itemsToAdd;

            var updateResult = await _repositoryManager.DiscountCode.UpdateDiscountCode(check.Data, trackChanges);

            return new ServiceResponseModel<GetDiscountCodeDto> ()
            {
                Data = mapper.Map<GetDiscountCodeDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status

            };

        }

        

        public async Task<ServiceResponseModel<GetDiscountCodeDto>> AddUse(string discountCode, string orderId)
        {
            var order = await _repositoryManager.Order.GetOrder(orderId, true);
            if (order.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "Order Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingDiscountCode = await _repositoryManager.DiscountCode.GetDiscountCodeByCode(discountCode, true);

            if (existingDiscountCode.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "DiscountCode not found",
                    Status = ResponseStatus.NotFound 
                };
            }

            //await repository.AddAsync(new DiscountCodeOrder(discountCodeId, orderId, beforeDiscountAmount, afterDiscountAmount), token);

            existingDiscountCode.Data.LimitCount += 1;
            var updateResult = await _repositoryManager.DiscountCode.UpdateDiscountCode(existingDiscountCode.Data, true);

            return new ServiceResponseModel<GetDiscountCodeDto>()
            {
                Data = mapper.Map<GetDiscountCodeDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetDiscountCodeDto>>> GetAllDiscountCodes()
        {
            var DiscountCodes = await _repositoryManager.DiscountCode
                .GetAllDiscountCodes(false);

            return new ServiceResponseModel<List<GetDiscountCodeDto>>()
            {
                Data = mapper.Map<List<GetDiscountCodeDto>>(DiscountCodes.Data),
                Message = DiscountCodes.Message,
                Status = DiscountCodes.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetDiscountCodeDto>>> GetAllDiscountCodesByRes(DateFilter model, string restaurantId, bool trackChanges)
        {
            var DiscountCodes = await _repositoryManager.DiscountCode
                .GetAllDiscountCodesByRes(model, restaurantId, trackChanges);

            return new ServiceResponseModel<List<GetDiscountCodeDto>>()
            {
                Data = mapper.Map<List<GetDiscountCodeDto>>(DiscountCodes.Data),
                Message = DiscountCodes.Message,
                Status = DiscountCodes.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetDiscountCodeDto>>> GetAllUnExpired(string restaurantId, bool trackChanges)
        {
            var DiscountCodes = await _repositoryManager.DiscountCode
                .GetAllUnExpired(restaurantId, trackChanges);

            return new ServiceResponseModel<List<GetDiscountCodeDto>>()
            {
                Data = mapper.Map<List<GetDiscountCodeDto>>(DiscountCodes.Data),
                Message = DiscountCodes.Message,
                Status = DiscountCodes.Status
            };
        }


        public async Task<ServiceResponseModel<GetDiscountCodeDto>> GetDiscountCode(string DiscountCodeId, bool trackChanges)
        {
            var result = await _repositoryManager.DiscountCode.GetDiscountCode(DiscountCodeId, trackChanges);

            return new ServiceResponseModel<GetDiscountCodeDto>()
            {
                Data = mapper.Map<GetDiscountCodeDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetDiscountCodeDto>> ToggleDiscountCode(string discountCodeId)
        {
            var checkForDiscountCode = await _repositoryManager.DiscountCode.GetDiscountCode(discountCodeId, true);

            if (checkForDiscountCode.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetDiscountCodeDto>()
                {
                    Message = "DiscountCode not found",
                    Status = ResponseStatus.NotFound 
                };
            }

            checkForDiscountCode.Data.IsActive = !checkForDiscountCode.Data.IsActive;
            var updateResult = await _repositoryManager.DiscountCode.UpdateDiscountCode(checkForDiscountCode.Data, true);

            return new ServiceResponseModel<GetDiscountCodeDto>()
            {
                Data = mapper.Map<GetDiscountCodeDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}