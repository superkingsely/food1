using AutoMapper;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.ViewModel;

namespace Service.Automapper
{
    public class RuntimeProfile : Profile
    {
        public RuntimeProfile()
        {
            CreateMap<CreateAdminDto, BaseUser>();

            CreateMap<Admin, GetAdminDto>()
            .ForMember(c => c.RoleName, option => option
            .MapFrom(c => c.User.RoleName));
            CreateMap<Admin, GetAdminSummary>()
            .ForMember(c => c.Id, option => option
            .MapFrom(c => c.Id))
            .ForMember(c => c.Name, option => option
            .MapFrom(c => c.FirstName + " " + c.LastName));

            CreateMap<AddStaffDto, BaseUser>();

            CreateMap<Restaurant, GetRestaurantDto>()
            .ForMember(c => c.IncludeAmountSold, option => option
            .MapFrom(c => c.RestaurantSetting.IncludeAmountSold))
            .ForMember(c => c.CanChangeRevCenter, option => option
            .MapFrom(c => c.RestaurantSetting.CanChangeRevCenter))
            .ForMember(c => c.AutoSwitch, option => option
            .MapFrom(c => c.RestaurantSetting.AutoSwitch))
            .ForMember(c => c.MerchantId, option => option
            .MapFrom(c => c.RestaurantSetting.MerchantId))
            .ForMember(c => c.ShowInActive, option => option
            .MapFrom(c => c.RestaurantSetting.ShowInActive))
            .ForMember(c => c.ReceiptRequired, option => option
            .MapFrom(c => c.RestaurantSetting.ReceiptRequired))
            .ForMember(c => c.TaxInclusiveNote, option => option
            .MapFrom(c => c.RestaurantSetting.TaxInclusiveNote))
             .ForMember(c => c.PoThreshold, option => option
            .MapFrom(c => c.RestaurantSetting.PoThreshold));

            CreateMap<Restaurant, GetWhatsappResDto>();

            CreateMap<Restaurant, GetWhatsappRestaurantDto>();

            CreateMap<Restaurant, GetZenbedResDto>();

            CreateMap<RevenueCenter, GetRevenueCenterDto>()
            .ForMember(c => c.Email, option => option
            .MapFrom(c => c.Restaurant.Email));

            CreateMap<RevenueCenter, GetOfficeRevenueCenterDto>();

            CreateMap<RevenueCenter, GetZenbedCenterDto>();

            CreateMap<ItemRevenueCenter, GetItemRevenueCenterDto>()
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.SellingPrice, option => option
            .MapFrom(c => c.Price));

            CreateMap<ItemRevenueCenter, GetItemRevenueCenterLite>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.SellingPrice, option => option
            .MapFrom(c => c.Price));

            CreateMap<ItemRevenueCenter, GetStockItemRevenueCenterDto>()
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.CostPrice, option => option
            .MapFrom(c => c.CostPrice));

            CreateMap<PackageRevenueCenter, GetPackageRevenueCenterDto>()
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.ItemPackage, option => option
            .MapFrom(c => c.ItemPackage.Name))
            .ForMember(c => c.SellingPrice, option => option
            .MapFrom(c => c.Price));

            CreateMap<ParentRevenueCenter, GetParentRevenueCenterDto>()
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.ItemParent, option => option
            .MapFrom(c => c.ItemParent.Name))
            .ForMember(c => c.SellingPrice, option => option
            .MapFrom(c => c.Price));

            CreateMap<RecipeRevenueCenter, GetRecipeRevenueCenterDto>()
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.ItemRecipe, option => option
            .MapFrom(c => c.ItemRecipe.Name))
            .ForMember(c => c.SellingPrice, option => option
            .MapFrom(c => c.Price));

            CreateMap<ClassRevenueCenter, GetClassRevenueCenterDto>()
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));

            CreateMap<TaxRevenueCenter, GetTaxRevenueCenterDto>()
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.Tax, option => option
            .MapFrom(c => c.Tax.Name));

            CreateMap<RevCenterArea, GetRevCenterAreaDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.ItemPreparationArea, option => option
            .MapFrom(c => c.ItemPreparationArea.Name))
            .ForMember(c => c.RevenueCenterId, option => option
            .MapFrom(c => c.ItemPreparationArea.RevenueCenterId))
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.ItemPreparationArea.RevenueCenter.Name))
            .ForMember(c => c.PrinterIp, option => option
            .MapFrom(c => c.ItemPreparationArea.PrinterIp));

            CreateMap<RecipeArea, GetRecipeAreaDto>()
            .ForMember(c => c.ItemRecipe, option => option
            .MapFrom(c => c.ItemRecipe.Name))
            .ForMember(c => c.ItemPreparationArea, option => option
            .MapFrom(c => c.ItemPreparationArea.Name))
            .ForMember(c => c.RevenueCenterId, option => option
            .MapFrom(c => c.ItemPreparationArea.RevenueCenterId))
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.ItemPreparationArea.RevenueCenter.Name));

            CreateMap<Table, GetTableDto>();

            CreateMap<Staff, Staff>();

            CreateMap<Staff, GetStaffDto>()
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.ItemPreparationArea, option => option
            .MapFrom(c => c.ItemPreparationArea.Name))
            .ForMember(c => c.OldPin, option => option
            .MapFrom(c => c.User.EncryptPin))
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.Logo, option => option
            .MapFrom(c => c.RevenueCenter.Logo))
            .ForMember(c => c.Driver, option => option
            .MapFrom(c => c.Driver))
            .ForMember(c => c.RestaurantType, option => option
            .MapFrom(c => c.Restaurant.RestaurantType));

            CreateMap<ItemPreparationArea, GetItemPreparationAreaDto>();

            CreateMap<ChargeType, GetChargeTypeDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name));

            CreateMap<ItemClass, GetItemClassDto>();

            CreateMap<ItemPurchase, GetItemPurchaseDto>();

            CreateMap<Item, Item>();

            CreateMap<Item, GetItemDto>();
            CreateMap<Item, GetItemDtoV2>()
            .ForMember(c => c.ToppingClass, option => option
            .MapFrom(c => c.ToppingClass.Name))
            .ForMember(c => c.InventoryUOM, option => option
            .MapFrom(c => c.InventoryUOM.Name));

            CreateMap<Item, GetItemDtoLite>();


            CreateMap<Item, GetTotalItemDtoV2>();

            CreateMap<Item, GetSimpleItemDto>();

            CreateMap<Item, GetSimplifiedItemDto>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));

            CreateMap<Item, GetSimplifiedItemDtoV2>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name))
            .ForMember(c => c.ToppingClass, option => option
            .MapFrom(c => c.ToppingClass.Name))
            .ForMember(c => c.UnitOfMeasure, option => option
            .MapFrom(c => c.UnitOfMeasurement.UnitCode));


            CreateMap<Item, GetOfficeItemDto>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));

            CreateMap<Item, GetOfficeItemDtoV2>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name))
            .ForMember(c => c.UnitOfMeasure, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name))
            .ForMember(c => c.CostPrice, option => option
            .MapFrom(c => c.CostPrice));

            CreateMap<Item, GetSlideShowDto>();

            CreateMap<SlideImage, GetSlideImageDto>()
            .ForMember(c => c.ImageUrl, option => option
            .MapFrom(c => c.ImageUrl));

            CreateMap<Item, SearchByName>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name))
            .ForMember(c => c.UnitOfMeasure, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name))
            .ForMember(c => c.CostPrice, option => option
            .MapFrom(c => c.CostPrice))
            .ForMember(c => c.InventoryUOM, option => option
            .MapFrom(c => c.InventoryUOM.Name));

            CreateMap<Item, GetStockItemsDto>()
            .ForMember(c => c.UnitOfMeasure, option => option
            .MapFrom(c => c.InventoryUOM.Name))
            .ForMember(c => c.UnitOfMeasurementId, option => option
            .MapFrom(c => c.InventoryUOMId));


            CreateMap<Item, GetMultipleItemDto>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));

            CreateMap<Item, GetMultipleItemDtoV2>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));

            CreateMap<Item, GetMenuItemDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.Email, option => option
            .MapFrom(c => c.Restaurant.Email))
            .ForMember(c => c.PhoneNo, option => option
            .MapFrom(c => c.Restaurant.ContactNumber))
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));

            // CreateMap<Item, CheckUOM>()
            // .ForMember(c => c.Name, option => option
            // .MapFrom(c => c.Name));


            CreateMap<ItemPackage, GetItemPackageDto>();


            CreateMap<ItemPackage, GetSimplifiedItemPackageDto>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));


            CreateMap<PackageSlideImage, GetPkgSlideImageDto>()
            .ForMember(c => c.ImageUrl, option => option
            .MapFrom(c => c.ImageUrl));

            CreateMap<ItemPackage, GetPkgSlideItemDto>()
            .ForMember(c => c.Id, option => option
            .MapFrom(c => c.Id));
            // .ForMember(c => c.RevenueCenter, option => option
            // .MapFrom(c => c.RevenueCenter.Name));

            CreateMap<ItemPackage, GetOfficeItemPackageDto>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));
            // .ForMember(c => c.RevenueCenter, option => option
            // .MapFrom(c => c.RevenueCenter.Name));

            CreateMap<ItemParent, GetItemParentDto>();

            CreateMap<ItemParent, GetSimpleItemParentDto>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));

            CreateMap<ItemParent, GetSimplifiedItemParentDto>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));

            CreateMap<ItemParent, GetParSlideItemDto>();

            CreateMap<ParentSlideImage, GetParSlideImageDto>()
            .ForMember(c => c.ImageUrl, option => option
            .MapFrom(c => c.ImageUrl));
            // .ForMember(c => c.RevenueCenter, option => option
            // .MapFrom(c => c.RevenueCenter.Name));

            CreateMap<ItemParent, GetOfficeItemParentDto>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));
            // .ForMember(c => c.RevenueCenter, option => option
            // .MapFrom(c => c.RevenueCenter.Name));

            CreateMap<ItemParent, SearchParentByName>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name))
            .ForMember(c => c.UnitOfMeasure, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name));

            CreateMap<ItemPackage, SearchPackageByName>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name))
            .ForMember(c => c.UnitOfMeasure, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name))
            .ForMember(c => c.CostPrice, option => option
            .MapFrom(c => c.CostPrice));

            CreateMap<PackageItem, GetPackageItemDto>()
            .ForMember(c => c.ItemId, option => option
            .MapFrom(c => c.Item.Id))
            .ForMember(c => c.ItemName, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.ItemUnit, option => option
            .MapFrom(c => c.Item.Unit))
            .ForMember(c => c.ItemGroup, option => option
            .MapFrom(c => c.Item.ItemGroup))
            .ForMember(c => c.ItemClassId, option => option
            .MapFrom(c => c.Item.ItemClassId))
            .ForMember(c => c.Limit, option => option
            .MapFrom(c => c.Item.Limit))
            .ForMember(c => c.BaseUnit, option => option
            .MapFrom(c => c.Item.BaseUnit))
            .ForMember(c => c.ItemPreparationAreaId, option => option
            .MapFrom(c => c.ItemPreparationAreaId))
            .ForMember(c => c.RecipeParents, option => option
            .MapFrom(c => c.Item.RecipeParents.Select(c => new GetRecipeParentDto()
            {
                Id = c.Id,
                ItemParentId = c.ItemParentId,
                Name = c.Name,
                Unit = c.Unit,
                //CostPrice = c.,
                SellingPrice = c.SellingPrice,
                Quantity = c.Quantity,
                MaxQty = c.MaxQty,
                UnitOfMeasure = c.ItemParent.UnitOfMeasurement.Name,
                ItemParent = new GetSimpleItemParentDto()
                {
                    Id = c.Id,
                    ItemParentId = c.ItemParentId,
                    ItemClassId = c.ItemParent.ItemClassId,
                    ItemClass = c.ItemParent.ItemClass.Name,
                    InnerPrice = c.ItemParent.InnerPrice,
                    ItemGroup = c.ItemParent.ItemGroup,
                    ItemsInParent = c.ItemParent.ItemsInParent.Select(c => new GetParentItemDto()
                    {
                        ItemId = c.ItemId,
                        ItemClassId = c.Item.ItemClassId,
                        ItemName = c.Item.Name,
                        ItemGroup = c.Item.ItemGroup,
                        ItemPreparationAreaId = c.ItemPreparationAreaId,
                        CostPrice = c.Item.CostPrice,
                        SellingPrice = c.SellingPrice,
                    }).ToList(),


                }

            })));

            // .ForMember(c => c.ItemPreparationAreaId, option => option
            // .MapFrom(c => c.Item.ItemPreparationAreaId));

            CreateMap<PackageParentItem, GetPackageParentItemDto>();

            CreateMap<ItemParentBody, GetParentItemDto>()
            .ForMember(c => c.ItemId, option => option
            .MapFrom(c => c.Item.Id))
            .ForMember(c => c.ItemName, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.ItemGroup, option => option
            .MapFrom(c => c.Item.ItemGroup))
            .ForMember(c => c.ItemClassId, option => option
            .MapFrom(c => c.Item.ItemClassId))
            .ForMember(c => c.ItemPreparationAreaId, option => option
            .MapFrom(c => c.ItemPreparationAreaId))
            .ForMember(c => c.CostPrice, option => option
            .MapFrom(c => c.Item.CostPrice));
            // .ForMember(c => c.RecipeParents, option => option
            // .MapFrom(c => c.Item.RecipeParents.Select(c => new GetRecipeParentDto ()
            // {
            //     Id = c.Id,
            //     Name = c.Name,
            //     Unit = c.Unit,
            //     CostPrice = c.Item.CostPrice,
            //     SellingPrice = c.SellingPrice,
            //     Quantity = c.Quantity, 
            //     MaxQty = c.MaxQty,
            //     UnitOfMeasure = c.Item.UnitOfMeasurement.Name

            // })));

            CreateMap<OrderCharge, GetOrderChargeDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.Name, option => option
            .MapFrom(c => c.ChargeType.Name));

            CreateMap<OrderCharge, WhatsappOrderChargeDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.Name, option => option
            .MapFrom(c => c.ChargeType.Name));

            CreateMap<ChargeSource, GetChargeSourceDto>()
            .ForMember(c => c.Name, option => option
            .MapFrom(c => c.Source.Name));

            CreateMap<ChargeService, GetChargeServiceDto>()
            .ForMember(c => c.OrderCharge, option => option
            .MapFrom(c => c.OrderCharge.ChargeType.Name));

            CreateMap<ChargeRevenueCenter, GetChargeRevsDto>()
            .ForMember(c => c.Name, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.RevenueCenterId, option => option
            .MapFrom(c => c.RevenueCenter.Id));

            CreateMap<OrderPaymentChannel, GetOrderPaymentChannelDto>();

            CreateMap<Order, GetOrderDto>()
            .ForMember(c => c.TableNumber, option => option
            .MapFrom(c => c.Table.TableNumber))
            .ForMember(c => c.Source, option => option
            .MapFrom(c => c.Source.Name))
            .ForMember(c => c.CreatedBy, option => option
            .MapFrom(c => c.CreatedBy.FirstName + " " + c.CreatedBy.LastName))
            .ForMember(c => c.Driver, option => option
            .MapFrom(c => c.Driver != null ? c.Driver.FirstName + " " + c.Driver.LastName : c.DriverName))
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.DateCreated, option => option
            .MapFrom(c => c.DateCreated))
            .ForMember(c => c.Reference, option => option
            .MapFrom(c => c.Transaction.ReferenceNumber))
            .ForMember(c => c.PriceList, option => option
            .MapFrom(c => c.PriceList.Name));

            CreateMap<Order, GetKdsOrderDto>()
            .ForMember(c => c.TableNumber, option => option
            .MapFrom(c => c.Table.TableNumber))
            .ForMember(c => c.Source, option => option
            .MapFrom(c => c.Source.Name))
            .ForMember(c => c.CreatedBy, option => option
            .MapFrom(c => c.CreatedBy.FirstName + " " + c.CreatedBy.LastName))
            .ForMember(c => c.Driver, option => option
            .MapFrom(c => c.Driver != null ? c.Driver.FirstName + " " + c.Driver.LastName : c.DriverName))
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.DateCreated, option => option
            .MapFrom(c => c.DateCreated));
            // .ForMember(c => c.Items, option => option
            // .MapFrom( c => c.Items.Select(c => new GetItemOrderDto ()
            // {
            //     Adjustments = c.Order.Adjustments,
            //     ItemPreparationArea = c.ItemPreparationArea.Name,
            //     TableName = c.Order.Table.Name,
            //     StaffName = c.Order.CreatedBy.FirstName + " " + c.Order.CreatedBy.LastName,
            //     Id = c.Id,
            //     ItemId = c.ItemId,
            //     ItemPackageId = c.ItemPackageId,
            //     ItemParentId = c.ItemParentId,
            //     ItemRecipeId = c.ItemRecipeId,
            //     ItemPreparationAreaId = c.ItemPreparationAreaId,
            //     OrderId = c.OrderId,
            //     SalesChannel = c.SalesChannel,
            //     Name = c.Name,
            //     Amount = c.Amount,
            //     Quantity = c.Quantity,
            //     RejectReason = c.RejectReason,
            //     ItemStatus = c.ItemStatus.ToString(),
            //     IsActive = c.IsActive

            // })));

            CreateMap<Order, GetWebOrderDto>()
            .ForMember(c => c.Source, option => option
            .MapFrom(c => c.Source.Name))
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.DateCreated, option => option
            .MapFrom(c => c.DateCreated));


            CreateMap<Order, GetSimplifiedOrderDto>()
            .ForMember(c => c.TableNumber, option => option
            .MapFrom(c => c.Table.TableNumber))
            .ForMember(c => c.StaffName, option => option
            .MapFrom(c => c.CreatedBy.FirstName + " " + c.CreatedBy.LastName));


            CreateMap<ItemOrder, GetItemOrderDto>()
            .ForMember(c => c.ItemPackage, option => option
            .MapFrom(c => c.ItemPackage.Name))
            // .ForMember(c => c.ItemRecipe, option => option
            // .MapFrom(c => c.ItemRecipe.Name))
            .ForMember(c => c.ItemParent, option => option
            .MapFrom(c => c.ItemParent.Name))
            .ForMember(c => c.Adjustments, option => option
            .MapFrom(c => c.Order.Adjustments))
            .ForMember(c => c.ItemPreparationArea, option => option
            .MapFrom(c => c.ItemPreparationArea.Name))
            .ForMember(c => c.DateCreated, option => option
            .MapFrom(c => c.DateCreated))
            .ForMember(c => c.TableName, option => option
            .MapFrom(c => c.Order.Table.Name))
            .ForMember(c => c.StaffName, option => option
            .MapFrom(c => c.Order.CreatedBy.FirstName + " " + c.Order.CreatedBy.LastName))
            .ForMember(c => c.IsSplitOrder, option => option
            .MapFrom(c => c.Order.IsSplitOrder))
            .ForMember(c => c.UnitOfMeasure, option => option
            .MapFrom(c => c.Item.UnitOfMeasurement.UnitCode))
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name))
            .ForMember(c => c.PrepTime, option => option
            .MapFrom(c => c.Item.PrepTime));

            CreateMap<ItemOrder, GetKdsItemOrderDto>()
            .ForMember(c => c.ItemPackage, option => option
            .MapFrom(c => c.ItemPackage.Name))
            .ForMember(c => c.RestaurantId, option => option
            .MapFrom(c => c.Order.RestaurantId))
            .ForMember(c => c.RevenueCenterId, option => option
            .MapFrom(c => c.Order.RevenueCenterId))
            .ForMember(c => c.ItemParent, option => option
            .MapFrom(c => c.ItemParent.Name))
            .ForMember(c => c.Adjustments, option => option
            .MapFrom(c => c.Order.Adjustments))
            .ForMember(c => c.PrepTime, option => option
            .MapFrom(c => c.Item.PrepTime))
            .ForMember(c => c.ItemPreparationArea, option => option
            .MapFrom(c => c.ItemPreparationArea.Name))
            .ForMember(c => c.DateCreated, option => option
            .MapFrom(c => c.DateCreated));
            // .ForMember(c => c.ItemClass, option => option
            // .MapFrom(c => c.ItemClass.Name));

            //      CreateMap<ItemOrder, ListItemOrder>()
            //     .ForMember(c => c.Items, option => option
            //     .MapFrom(c => new GetItemOrderDto
            //     {
            //         Adjustments = c.Order.Adjustments,
            //         ItemPreparationArea = c.ItemPreparationArea.Name,
            //         TableName = c.Order.Table.Name,
            //         StaffName = c.Order.CreatedBy.FirstName + " " + c.Order.CreatedBy.LastName,
            //         Id = c.Id,
            //         ItemId = c.ItemId,
            //         ItemPackageId = c.ItemPackageId,
            //         ItemParentId = c.ItemParentId,
            //         ItemRecipeId = c.ItemRecipeId,
            //         ItemPreparationAreaId = c.ItemPreparationAreaId,
            //         OrderId = c.OrderId,
            //         SalesChannel = c.SalesChannel,
            //         Name = c.Name,
            //         Amount = c.Amount,
            //         Quantity = c.Quantity,
            //         RejectReason = c.RejectReason,
            //         ItemStatus = c.ItemStatus.ToString(),
            //         IsActive = c.IsActive

            //     }))
            //    ;

            CreateMap<ChargeOrder, GetChargeOrderDto>()
            .ForMember(c => c.ChargeType, option => option
            .MapFrom(c => c.ChargeType.Name));

            CreateMap<PaymentChannel, GetPaymentChannelDto>();

            CreateMap<Reservation, GetReservationDto>()
            .ForMember(c => c.TableId, option => option
            .MapFrom(c => c.Table.Id))
            .ForMember(c => c.RevenueCenterId, option => option
            .MapFrom(c => c.Table.RevenueCenterId))
            .ForMember(c => c.RevenueCenterName, option => option
            .MapFrom(c => c.Table.RevenueCenter.Name));

            CreateMap<DiscountCode, GetDiscountCodeDto>()
            .ForMember(c => c.CreatedBy, option => option
            .MapFrom(c => c.CreatedBy.FirstName + " " + c.CreatedBy.LastName))
            .ForMember(c => c.RestaurantName, option => option
            .MapFrom(c => c.Restaurant.Name));

            CreateMap<DiscountItem, GetDiscountItems>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.ItemPackage, option => option
            .MapFrom(c => c.ItemPackage.Name))
             .ForMember(c => c.ItemParent, option => option
            .MapFrom(c => c.ItemParent.Name));

            CreateMap<UnitOfMeasurement, GetUnitOfMeasurementDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name));

            CreateMap<Vendor, GetVendorDto>();

            CreateMap<VendorItems, GetVendorItemsDto>()
            .ForMember(c => c.Vendor, option => option
            .MapFrom(c => c.Vendor.Name))
            .ForMember(c => c.Name, option => option
            .MapFrom(c => c.Item.Name));

            CreateMap<ItemVendor, GetItemVendorDto>()
            .ForMember(c => c.VendorName, option => option
            .MapFrom(c => c.Vendor.Name));

            CreateMap<Tax, GetTaxDto>();

            CreateMap<OrderTax, GetOrderTaxDto>()
            .ForMember(c => c.Tax, option => option
            .MapFrom(c => c.Tax.Name))
            .ForMember(c => c.Rate, option => option
            .MapFrom(c => c.Rate));

            CreateMap<Source, GetSourceDto>();

            CreateMap<ItemSource, GetItemSourceDto>();

            CreateMap<ItemPackageSource, GetItemPackageSourceDto>();

            CreateMap<ItemParentSource, GetItemParentSourceDto>();

            CreateMap<ItemRecipeSource, GetItemRecipeSourceDto>();

            CreateMap<ItemClassSource, GetItemClassSourceDto>();

            CreateMap<ItemRecipe, GetItemRecipeDto>();

            CreateMap<ItemRecipe, GetItemRecipeDtoV2>();

            CreateMap<ItemRecipe, GetSimpleItemRecipeDto>();
            CreateMap<ItemRecipe, GetPOSItemRecipeDto>();

            CreateMap<ItemRecipe, GetSimplifiedItemRecipeDto>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));
            // .ForMember(c => c.RevenueCenter, option => option
            // .MapFrom(c => c.RevenueCenter.Name));

            CreateMap<ItemRecipe, GetOfficeItemRecipeDto>()
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));
            // .ForMember(c => c.RevenueCenter, option => option
            // .MapFrom(c => c.RevenueCenter.Name));

            CreateMap<PackageRecipeItem, GetPackageRecipeItemDto>()
            .ForMember(c => c.CostPrice, option => option
            .MapFrom(c => c.ItemRecipe.CostPrice));

            CreateMap<PackageRecipeItem, GetSimpPackageRecipeItemDto>()
            .ForMember(c => c.ItemRecipe, option => option
            .MapFrom(c => c.ItemRecipe.Name))
            .ForMember(c => c.CostPrice, option => option
            .MapFrom(c => c.ItemRecipe.CostPrice));


            CreateMap<RecipeItem, GetRecipeItemDto>();

            CreateMap<ParentRecipe, GetParentRecipeDto>()
            .ForMember(c => c.CostPrice, option => option
            .MapFrom(c => c.ItemRecipe.CostPrice));

            CreateMap<ParentRecipe, GetSimpParentRecipeDto>()
            .ForMember(c => c.ItemRecipe, option => option
            .MapFrom(c => c.ItemRecipe.Name))
            .ForMember(c => c.CostPrice, option => option
            .MapFrom(c => c.ItemRecipe.CostPrice));

            CreateMap<RecipeParent, GetRecipeParentDto>()
            .ForMember(c => c.UnitOfMeasure, option => option
            .MapFrom(c => c.ItemParent.UnitOfMeasurement.Name));

            CreateMap<RecipeParent, GetRecipeParentDtoLite>();

            CreateMap<BaseUser, GetUserDto>();

            CreateMap<Session, GetSessionDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.StaffName, option => option
            .MapFrom(c => c.User.FirstName + " " + c.User.LastName))
            .ForMember(c => c.ClosedBy, option => option
            .MapFrom(c => c.ClosedBy.FirstName + " " + c.ClosedBy.LastName));

            CreateMap<StoreLocation, GetStoreLocationDto>()
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name));

            CreateMap<ItemLocation, GetItemLocationDto>()
            .ForMember(c => c.StoreLocation, option => option
            .MapFrom(c => c.StoreLocation.Name))
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.RevenueCenterId, option => option
            .MapFrom(c => c.StoreLocation.RevenueCenterId))
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.StoreLocation.RevenueCenter.Name));

            CreateMap<StockRequest, GetStockRequestDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.SenderLocation, option => option
            .MapFrom(c => c.SenderLocation.Name))
            .ForMember(c => c.DeliveryLocation, option => option
            .MapFrom(c => c.DeliveryLocation.Name))
            .ForMember(c => c.SenderRestaurant, option => option
            .MapFrom(c => c.SenderRestaurant.Name))
            .ForMember(c => c.Vendor, option => option
            .MapFrom(c => c.Vendor.Name))
            .ForMember(c => c.ApprovedBy, option => option
            .MapFrom(c => c.ApprovedBy.FirstName + " " + c.ApprovedBy.LastName))
            .ForMember(c => c.RequestedBy, option => option
            .MapFrom(c => c.RequestedBy.FirstName + " " + c.RequestedBy.LastName))
            .ForMember(c => c.RejectedBy, option => option
            .MapFrom(c => c.RejectedBy.FirstName + " " + c.RejectedBy.LastName));
            // .ForMember(c => c.RequestDate, option => option
            // .MapFrom(c => c.RequestDate));

            CreateMap<StockRequest, GetListStockRequestDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            // .ForMember(c => c.SenderLocation, option => option
            // .MapFrom(c => c.SenderLocation.Name))
            .ForMember(c => c.DeliveryLocation, option => option
            .MapFrom(c => c.DeliveryLocation.Name))
            .ForMember(c => c.RequestedBy, option => option
            .MapFrom(c => c.RequestedBy.FirstName + " " + c.RequestedBy.LastName))
            .ForMember(c => c.ApprovedBy, option => option
            .MapFrom(c => c.ApprovedBy.FirstName + " " + c.ApprovedBy.LastName))
            .ForMember(c => c.RejectedBy, option => option
            .MapFrom(c => c.RejectedBy.FirstName + " " + c.RejectedBy.LastName))
            .ForMember(c => c.Vendor, option => option
            .MapFrom(c => c.Vendor.Name));
            // .ForMember(c => c.RequestDate, option => option
            // .MapFrom(c => c.RequestDate.ToUniversalTime()));

            CreateMap<StockLog, GetStockLogDto>();

            CreateMap<DeductionLog, GetDeductionLogDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.UnitOfMeasurement, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name))
            .ForMember(c => c.StoreLocation, option => option
            .MapFrom(c => c.StoreLocation.Name))
            .ForMember(c => c.OriginLocation, option => option
            .MapFrom(c => c.OriginLocation.Name));

            CreateMap<ItemRequest, GetItemRequestDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.UnitOfMeasurement, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name));

            CreateMap<StockRequest, PurchaseOrder>()
                .ForMember(dest => dest.StockRequestId, option => option
                .MapFrom(src => src.Id))
                .ForMember(dest => dest.ConfirmationDate, option => option
                .MapFrom(src => src.DateCreated))
                .ForMember(dest => dest.Status, option => option
                .MapFrom(src => PurchaseOrderStatus.Draft))
                .ForMember(dest => dest.Items, option => option
                .MapFrom(src => src.Items.Select(c => new ItemPurchaseRequest()
                {
                    StoreLocationId = src.DeliveryLocationId,
                    ItemRequestId = c.Id,
                    Quantity = c.QuantityDesired,
                    //QuantityUOM = c.QuantityUOM,
                    UnitOfMeasurementId = c.UnitOfMeasurementId,
                    DateCreated = DateTime.UtcNow
                })));

            CreateMap<PurchaseOrder, GetPurchaseOrderDto>()
                .ForMember(dest => dest.Vendor, option => option
                .MapFrom(src => src.StockRequest.Vendor.Name))
                .ForMember(dest => dest.RequestedBy, option => option
                .MapFrom(src => src.StockRequest.RequestedBy.FirstName + " " + src.StockRequest.RequestedBy.LastName))
                .ForMember(dest => dest.VendorId, option => option
                .MapFrom(src => src.StockRequest.VendorId))
                .ForMember(dest => dest.Location, option => option
                .MapFrom(src => src.StockRequest.DeliveryLocation.Name))
                .ForMember(dest => dest.ApprovedBy, option => option
                .MapFrom(src => src.ApprovedBy.FirstName + ' ' + src.ApprovedBy.LastName))
                .ForMember(dest => dest.RejectedBy, option => option
                .MapFrom(src => src.RejectedBy.FirstName + ' ' + src.RejectedBy.LastName))
                .ForMember(dest => dest.Status, option => option
                .MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.PurchaseCosts, option => option
                .MapFrom(src => src.PurchaseCosts.Select(c => new GetPurchaseCostDto()
                {
                    Description = c.Description,
                    UnitPrice = c.UnitPrice,
                    Tax = c.Tax
                }
                )))
                .ForMember(dest => dest.Items, option => option
                .MapFrom(src => src.Items.Select(c => new GetItemPurchaseRequestDto()
                {
                    Id = c.Id,
                    ItemId = c.ItemRequest.ItemId,
                    Item = c.ItemRequest.Item.Name,
                    StoreLocation = c.StoreLocation == null ? null : c.StoreLocation.Location,
                    StoreLocationId = c.StoreLocationId,
                    UnitOfMeasurementId = c.UnitOfMeasurementId,
                    Description = c.ItemRequest.Description,
                    Quantity = c.Quantity,
                    //QuantityUOM = c.QuantityUOM,
                    UnitOfMeasurement = c.UnitOfMeasurement.Name,
                    UnitPrice = c.UnitPrice,
                    SubTotal = c.SubTotal,
                    Tax = c.Tax,
                    ItemRequestId = c.ItemRequestId,
                    Total = c.Total
                }))); ;

            CreateMap<PurchaseReceipt, GetPurchaseReceiptDto>()
            .ForMember(dest => dest.Restaurant, option => option
            .MapFrom(src => src.Restaurant.Name))
            .ForMember(dest => dest.DeliveryLocation, option => option
            .MapFrom(src => src.PurchaseOrder == null ? src.DeliveryLocation.Name : src.PurchaseOrder.StockRequest.DeliveryLocation.Name))
            .ForMember(dest => dest.Vendor, option => option
            .MapFrom(src => src.PurchaseOrder == null ? src.Vendor.Name : src.PurchaseOrder.StockRequest.Vendor.Name))
            .ForMember(dest => dest.DateOrdered, option => option
            .MapFrom(src => src.PurchaseOrder == null ? src.DateCreated : src.PurchaseOrder.EffectiveDate))
            .ForMember(dest => dest.ReceivedBy, option => option
            .MapFrom(src => src.ReceivedBy.FirstName + " " + src.ReceivedBy.LastName))
            .ForMember(dest => dest.ApprovedBy, option => option
            .MapFrom(src => src.ApprovedBy.FirstName + " " + src.ApprovedBy.LastName))
            .ForMember(dest => dest.RejectedBy, option => option
            .MapFrom(src => src.RejectedBy.FirstName + " " + src.RejectedBy.LastName))
            .ForMember(dest => dest.Items, option => option
                .MapFrom(src => src.Items.Select(c => new GetItemPurchaseReceiptDto()
                {
                    Id = c.Id,
                    ReceivedQuantity = c.ReceivedQuantity,
                    PriceQty = c.PriceQty,
                    ItemPurchaseRequestId = c.ItemPurchaseRequestId ?? null,
                    PurchaseOrderId = c.ItemPurchaseRequest == null ? null : c.ItemPurchaseRequest.PurchaseOrderId,
                    ItemId = c.ItemPurchaseRequest == null ? c.ItemId : null,
                    Item = c.ItemPurchaseRequest == null ? c.Item.Name : c.ItemPurchaseRequest.ItemRequest.Item.Name,
                    Quantity = c.ItemPurchaseRequest == null ? c.Quantity : c.ItemPurchaseRequest.Quantity,
                    SubTotal = c.SubTotal,
                    Tax = c.Tax,
                    Description = c.ItemPurchaseRequest == null ? c.Description : c.ItemPurchaseRequest.ItemRequest.Description,
                    UnitOfMeasurementId = c.ItemPurchaseRequest == null ? c.UnitOfMeasurementId : c.ItemPurchaseRequest.UnitOfMeasurementId,
                    UnitOfMeasurement = c.ItemPurchaseRequest == null ? c.UnitOfMeasurement.Name : c.ItemPurchaseRequest.UnitOfMeasurement.Name,
                    Total = c.Total,
                    UnitPrice = c.UnitPrice,
                    ExpiryDate = c.ExpiryDate,
                    BatchNo = c.BatchNo
                }))); ;

            CreateMap<ItemPurchaseRequest, GetItemPurchaseRequestDto>()
            .ForMember(c => c.UnitOfMeasurement, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name))
            .ForMember(c => c.StoreLocation, option => option
            .MapFrom(c => c.StoreLocation.Name))
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.ItemRequest.Item.Name));

            CreateMap<UnitOfMeasurementRelationship, GetUOMRelationshipDto>()
            .ForMember(c => c.UnitOfMeasurement, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name))
            .ForMember(c => c.UnitTwo, option => option
            .MapFrom(c => c.UnitTwo.Name))
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name));

            CreateMap<ItemStoreLocation, GetItemStoreLocationDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.UnitOfMeasurement, option => option
            .MapFrom(c => c.Item.UnitOfMeasurement.Name))
            .ForMember(c => c.UnitOfMeasurementId, option => option
            .MapFrom(c => c.Item.UnitOfMeasurementId));

            CreateMap<ItemStoreLocation, GetItemStockDto>()
               .ForMember(dest => dest.Item, option => option
               .MapFrom(src => src.Item.Name))
               .ForMember(dest => dest.UnitOfMeasurement, option => option
               .MapFrom(src => src.Item.InventoryUOM.Name))
               .ForMember(dest => dest.UnitOfMeasurementId, option => option
               .MapFrom(src => src.Item.InventoryUOMId))
               .ForMember(dest => dest.StoreLocation, option => option
               .MapFrom(src => src.StoreLocation.Name));

            CreateMap<StockMovementLog, GetStockMovementLogDto>();

            CreateMap<StockRequest, StockTransfer>()
                .ForMember(dest => dest.DestinationTransferRequestId, option => option
                .MapFrom(src => src.DeliveryLocationId))
                .ForMember(dest => dest.RestaurantId, option => option
                .MapFrom(src => src.SenderRestaurantId))
                .ForMember(dest => dest.OriginatingTransferRequestId, option => option
                .MapFrom(src => src.SenderLocationId))
                .ForMember(dest => dest.StockRequestId, option => option
                .MapFrom(src => src.Id))
                .ForMember(dest => dest.Status, option => option
                .MapFrom(src => StockTransferStatus.Waiting))
                .ForMember(dest => dest.RequestDate, option => option
                .MapFrom(src => src.RequestDate))
                .ForMember(dest => dest.ScheduledDate, option => option
                .MapFrom(src => src.DateAccepted))
                .ForMember(dest => dest.Items, option => option
                .MapFrom(src => src.Items.Select(c => new ItemStockTransfer()
                {
                    QuantityNeeded = c.QuantityDesired,
                    ItemId = c.ItemId,
                    UnitOfMeasurementId = c.UnitOfMeasurementId,
                    //QuantityUOM = c.QuantityUOM,
                    DateCreated = DateTime.UtcNow
                })));

            CreateMap<StockTransfer, GetStockTransferDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.OriginatingTransferRequest, option => option
            .MapFrom(c => c.OriginatingTransferRequest.Name))
            .ForMember(c => c.DestinationTransferRequest, option => option
            .MapFrom(c => c.DestinationTransferRequest.Name))
            .ForMember(c => c.OriginatingTransferRequest, option => option
            .MapFrom(c => c.OriginatingTransferRequest.Name))
            .ForMember(c => c.ApprovedById, option => option
            .MapFrom(c => c.UserId))
            .ForMember(c => c.RejectedById, option => option
            .MapFrom(c => c.UserId))
            .ForMember(c => c.ApprovedBy, option => option
            .MapFrom(c => c.User.FirstName + " " + c.User.LastName))
            .ForMember(c => c.RejectedBy, option => option
            .MapFrom(c => c.User.FirstName + " " + c.User.LastName));

            CreateMap<ItemStockTransfer, GetItemStockTransferDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.UnitOfMeasurement, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name));

            CreateMap<StockTransferReceipt, GetStockTransferReceiptDto>()
                .ForMember(c => c.Restaurant, option => option
                .MapFrom(src => src.Restaurant.Name))
                .ForMember(c => c.ItemsReceived, option => option
                .MapFrom(src => src.ItemsReceived))
                .ForMember(c => c.StoreLocation, option => option
                .MapFrom(src => src.StoreLocation.Name))
                .ForMember(c => c.TransferStore, option => option
                .MapFrom(src => src.OriginLocation.Name))
                // .ForMember(c => c.OriginStoreLocation, option => option
                // .MapFrom(src => src.StockTransfer.OriginatingTransferRequest.Name))
                .ForMember(c => c.ApprovedBy, option => option
                .MapFrom(src => src.ApprovedBy.FirstName + " " + src.ApprovedBy.LastName))
                .ForMember(c => c.RejectedBy, option => option
                .MapFrom(src => src.RejectedBy.FirstName + " " + src.RejectedBy.LastName))
                .ForMember(c => c.ReceivedBy, option => option
                .MapFrom(src => src.ReceivedBy.FirstName + " " + src.ReceivedBy.LastName))
                .ForMember(dest => dest.DateOrdered, option => option
                .MapFrom(src => src.StockTransfer == null ? src.DateCreated : src.StockTransfer.RequestDate))
                .ForMember(dest => dest.Items, option => option
                .MapFrom(src => src.Items.Select(c => new GetItemStockTransferReceiptDto()
                {
                    Id = c.Id,
                    ReceivedQuantity = c.ReceivedQuantity,
                    ItemStockTransferId = c.ItemStockTransfer == null ? null : c.ItemStockTransferId,
                    UOM = c.ItemStockTransfer == null ? c.Item.InventoryUOM.Name : c.ItemStockTransfer.UnitOfMeasurement.Name,
                    // QuantityUOM = c.QuantityUOM,
                    Item = c.ItemStockTransfer == null ? c.Item.Name : c.ItemStockTransfer.Item.Name,
                    ExpiryDate = c.ExpiryDate,
                    BatchNo = c.BatchNo
                })));

            //CreateMap<ItemStockTransferReceipt, GetItemStockTransferReceiptDto>();

            CreateMap<StockTake, GetStockTakeDto>()
            .ForMember(c => c.User, option => option
            .MapFrom(c => c.User.FirstName + " " + c.User.LastName))
            .ForMember(c => c.StoreLocation, option => option
            .MapFrom(c => c.StoreLocation.Name))
            .ForMember(c => c.ApprovedBy, option => option
            .MapFrom(c => c.ApprovedBy.FirstName + " " + c.ApprovedBy.LastName))
            .ForMember(c => c.ApprovedBy, option => option
            .MapFrom(c => c.ApprovedBy.FirstName + " " + c.ApprovedBy.LastName))
            .ForMember(c => c.RejectedBy, option => option
            .MapFrom(c => c.RejectedBy.FirstName + " " + c.RejectedBy.LastName));

            CreateMap<ItemStockTake, GetItemStockTakeDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.ItemStore.Item.Name))
            .ForMember(c => c.UnitOfMeasurement, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name))
            .ForMember(c => c.ItemStore, option => option
            .MapFrom(c => c.ItemStore.StoreLocation.Name));

            CreateMap<StockAdjustment, GetStockAdjustmentDto>();

            CreateMap<ItemOrder, ItemOrder>();

            CreateMap<ItemOrder, RefundItemDto>()
            .ForMember(dest => dest.ItemOrderId, option => option
            .MapFrom(src => src.Id));

            CreateMap<RefundLog, GetRefundDto>();

            CreateMap<AddRestaurantSettingDto, RestaurantSetting>();

            CreateMap<RestaurantSetting, GetRestaurantSettingDto>();
            CreateMap<UpdateRestaurantSettingDto, RestaurantSetting>();

            CreateMap<PriceBook, GetPriceBookDto>();
            CreateMap<PriceBookItem, GetPriceBookItemDto>();
            CreateMap<ItemPrice, GetItemPriceDto>();

            CreateMap<ItemComponent, GetItemComponentDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.ItemBody.Item.Name))
            .ForMember(c => c.ItemGroup, option => option
            .MapFrom(c => c.ItemBody.Item.ItemGroup))
            .ForMember(c => c.UnitOfMeasurement, option => option
            .MapFrom(c => c.ItemBody.UnitOfMeasurement.Name))
            .ForMember(c => c.Quantity, option => option
            .MapFrom(c => c.ItemBody.Quantity))
            .ForMember(c => c.Unit, option => option
            .MapFrom(c => c.ItemBody.Unit))
            .ForMember(c => c.UnitOfMeasurementId, option => option
            .MapFrom(c => c.ItemBody.UnitOfMeasurementId))
            .ForMember(c => c.ItemId, option => option
            .MapFrom(c => c.ItemBody.ItemId))
            .ForMember(c => c.Cost, option => option
            .MapFrom(c => c.ItemBody.Cost));

            CreateMap<ScheduledReport, GetScheduledReportDto>()
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name));

            CreateMap<CustomClaim, GetRoleClaimDto>();

            CreateMap<UserRole, GetRoleDto>();

            CreateMap<RoleClaim, GetRoleClaimsDto>()
            .ForMember(c => c.RoleName, option => option
            .MapFrom(c => c.Role.Name))
            .ForMember(c => c.Claim, option => option
            .MapFrom(c => c.Claim.Name));

            CreateMap<CustomChannel, GetCustomChannelDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name));
            // .ForMember(c => c.RevenueCenter, option => option
            // .MapFrom(c => c.RevenueCenter.Name));

            CreateMap<ChannelRevenueCenter, GetChannelRevenueCenterDto>()
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name));

            CreateMap<CustomOrderChannel, GetCustomOrderChannelDto>();

            CreateMap<Promotion, GetPromotionDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name));

            CreateMap<PromoItem, GetPromoItemDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name));

            CreateMap<InventoryShift, GetInventoryShiftDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.UnitOfMeasurement, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name))
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.StoreLocation, option => option
            .MapFrom(c => c.StoreLocation.Name));

            CreateMap<ShiftReport, GetInventoryShiftDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.UnitOfMeasurement, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name))
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.StoreLocation, option => option
            .MapFrom(c => c.StoreLocation.Name))
            .ForMember(c => c.Initiator, option => option
            .MapFrom(c => c.Staff.FirstName + " " + c.Staff.LastName))
            .ForMember(c => c.ApprovedBy, option => option
            .MapFrom(c => c.ApprovedBy.FirstName + " " + c.ApprovedBy.LastName))
            .ForMember(c => c.RejectedBy, option => option
            .MapFrom(c => c.RejectedBy.FirstName + " " + c.RejectedBy.LastName));

            CreateMap<FinalShift, FinalShiftReportDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.StoreLocation, option => option
            .MapFrom(c => c.StoreLocation.Name))
            .ForMember(c => c.Initiator, option => option
            .MapFrom(c => c.Staff.FirstName + " " + c.Staff.LastName))
            .ForMember(c => c.ApprovedBy, option => option
            .MapFrom(c => c.ApprovedBy.FirstName + " " + c.ApprovedBy.LastName))
            .ForMember(c => c.RejectedBy, option => option
            .MapFrom(c => c.RejectedBy.FirstName + " " + c.RejectedBy.LastName))
            .ForMember(c => c.ShiftReports, option => option
            .MapFrom(c => c.ShiftReports.Select(c => new InventoryShiftDto()
            {
                Id = c.Id,
                Restaurant = c.Restaurant == null ? null : c.Restaurant.Name,
                Purchase = c.Purchase,
                Received = c.Received,
                TransferIn = c.TransferIn,
                TransferOut = c.TransferOut,
                QuantitySold = c.QuantitySold,
                Waste = c.Waste,
                //Activity = c.Reason,
                Reason = c.Reason,
                StoreLocation = c.StoreLocation == null ? null : c.StoreLocation.Name,
                UnitOfMeasurement = c.UnitOfMeasurement == null ? null : c.UnitOfMeasurement.Name,
                UnitOfMeasuremenId = c.UnitOfMeasurement == null ? null : c.UnitOfMeasurementId,
                OpeningQuantity = c.OpeningQuantity,
                Item = c.Item == null ? null : c.Item.Name,
                ItemId = c.Item == null ? null : c.ItemId,
                ClosingExpected = c.ClosingExpected,
                ClosingActual = c.ClosingActual,
                DateCreated = c.DateCreated,
                Variance = c.Variance

            })));

            CreateMap<FoodCostReport, GetFoodCostDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.UnitOfMeasurement, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name))
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.StoreLocation, option => option
            .MapFrom(c => c.StoreLocation.Name));

            CreateMap<FinalCost, FinalCostDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.StoreLocation, option => option
            .MapFrom(c => c.StoreLocation.Name))
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.StoreLocation, option => option
            .MapFrom(c => c.StoreLocation.Name))
            .ForMember(c => c.FoodCosts, option => option
            .MapFrom(c => c.FoodCosts.Select(c => new FoodCostDto()
            {
                Id = c.Id,
                // Restaurant = c.Restaurant.Name,
                TransferIn = c.TransferIn,
                TransferOut = c.TransferOut,
                QuantitySold = c.QuantitySold,
                Waste = c.Waste,
                StoreLocationId = c.StoreLocationId,
                StoreLocation = c.StoreLocation.Name,
                UnitOfMeasurementId = c.UnitOfMeasurementId,
                UnitOfMeasurement = c.UnitOfMeasurement.Name,
                OpeningQuantity = c.OpeningQuantity,
                ItemId = c.ItemId,
                Item = c.Item.Name,
                ClosingExpected = c.ClosingExpected,
                ClosingActual = c.ClosingActual,
                PricePerItem = c.PricePerItem,
                PricePerUnit = c.PricePerUnit,
                TotalAmountSold = c.TotalAmountSold,
                CostItem = c.CostItem,
                FoodCostPercentage = c.FoodCostPercentage,
                DateCreated = c.DateCreated,
                Variance = c.Variance

            })));

            CreateMap<Transformation, GetTransformationDto>()
            .ForMember(c => c.ReceivedBy, option => option
            .MapFrom(c => c.User.FirstName + " " + c.User.LastName))
            .ForMember(c => c.ApprovedBy, option => option
            .MapFrom(c => c.ApprovedBy.FirstName + " " + c.ApprovedBy.LastName))
            .ForMember(c => c.Recipe, option => option
            .MapFrom(c => c.Recipe.Name))
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.RevCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name))
            .ForMember(c => c.StoreLocation, option => option
            .MapFrom(c => c.StoreLocation.Name))
            .ForMember(c => c.StoreLocation, option => option
            .MapFrom(c => c.StoreLocation.Name))
            .ForMember(c => c.UnitOfMeasurement, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name));

            CreateMap<ItemTransformation, GetItemTransformationDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.StoreLocation, option => option
            .MapFrom(c => c.ItemStore.StoreLocation.Name))
            .ForMember(c => c.StoreLocationId, option => option
            .MapFrom(c => c.ItemStore.StoreLocationId))
            .ForMember(c => c.UnitOfMeasurement, option => option
            .MapFrom(c => c.UnitOfMeasurement.Name));

            CreateMap<FeatureItems, GetFeatureItemsDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.ImageUrl, option => option
            .MapFrom(c => c.Item.ImageUrl))
            .ForMember(c => c.ItemClass, option => option
            .MapFrom(c => c.ItemClass.Name));

            CreateMap<FeatureItems, GetWhatsappFeatureItemsDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.ImageUrl, option => option
            .MapFrom(c => c.Item.ImageUrl));

            CreateMap<BannerImages, GetBannerImagesDto>()
            .ForMember(c => c.ImageUrl, option => option
            .MapFrom(c => c.ImageUrl));

            CreateMap<MobileImages, GetMobileImagesDto>()
            .ForMember(c => c.ImageUrl, option => option
            .MapFrom(c => c.ImageUrl));

            CreateMap<OpeningHours, GetOpeningHoursDto>();
             CreateMap<StockTeams, GetStockTeamDto>();

            CreateMap<Customer, GetCustomerDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name));

            CreateMap<PriceList, GetPriceListDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name));

            CreateMap<ItemOrder, OrderItemViewModel>()
            .ForMember(c => c.Quantity, option => option
            .MapFrom(c => c.Quantity))
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Name))
            .ForMember(c => c.Amount, option => option
            .MapFrom(c => c.Amount));

            CreateMap<Blog, GetBlogDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name));

            CreateMap<Newsletter, GetNewsletterDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name));

            CreateMap<EmailList, GetEmailListDto>();

            CreateMap<ShiftList, GetShiftListDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name));

            CreateMap<ShiftItem, GetShiftItemDto>()
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name));

            CreateMap<NombaAccount, GetNombaAccountDto>();

            CreateMap<Loyalty, GetLoyaltyDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.Customer, option => option
            .MapFrom(c => c.Customer.FirstName + ' ' + c.Customer.LastName));

            CreateMap<LoyaltyConfig, GetLoyaltyConfigDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name));

            CreateMap<LoyaltyRev, GetLoyaltyRevDto>()
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name));

            CreateMap<Loyalty, GetCustomerLoyaltyDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.Customer, option => option
            .MapFrom(c => c.Customer.FirstName + ' ' + c.Customer.LastName));

            CreateMap<WhatsappAccount, GetWhatsappAccountDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.PhoneNumber, option => option
            .MapFrom(c => c.Restaurant.ContactNumber))
            .ForMember(c => c.WhatsappEnabled, option => option
            .MapFrom(c => c.Restaurant.WhatsappEnabled));

            CreateMap<OrderLog, GetOrderLogDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.RevenueCenter, option => option
            .MapFrom(c => c.RevenueCenter.Name));

            CreateMap<ItemLog, GetItemLogDto>()
            .ForMember(c => c.Restaurant, option => option
            .MapFrom(c => c.Restaurant.Name))
            .ForMember(c => c.Item, option => option
            .MapFrom(c => c.Item.Name))
            .ForMember(c => c.Staff, option => option
            .MapFrom(c => c.Staff.FirstName + ' ' + c.Staff.LastName));
            
            



           








        }
    }
}
