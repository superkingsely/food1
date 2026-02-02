using AutoMapper;
using Entities.DatabaseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IRepositoryManager
    {
        IAdminRepository Admin { get; }
        IRestaurantRepository Restaurant { get; }
        IRevenueCenterRepository RevenueCenter { get; }
        ITableRepository Table { get; }
        IStaffRepository Staff { get; }
        IItemPreparationAreaRepository ItemPreparationArea { get; }
        IChargeTypeRepository ChargeType { get; }
        IItemClassRepository ItemClass { get; }
        IItemPurchaseRepository ItemPurchase { get; }
        IItemPackageRepository ItemPackage { get; }
        IItemParentRepository ItemParent { get; }
        IItemRepository Item { get; }
        IItemOrderRepository ItemOrder { get; }
        IOrderChargeRepository OrderCharge { get; }
        IOrderPaymentChannelRepository OrderPaymentChannel { get; }
        IOrderRepository Order { get; }
        IUserRepository User { get; }
        IDiscountCodeRepository DiscountCode { get; }
        IReservationRepository Reservation { get; }
        IUnitOfMeasurementRepository UnitOfMeasurement { get; }
        IVendorRepository Vendor { get; }
        IVendorItemsRepository VendorItems { get; }
        ITaxRepository Tax { get; }
        ISourceRepository Source { get; }
        IItemRecipeRepository ItemRecipe { get; }
        IParentItemRepository ParentItem { get; }
        IParentRecipeRepository ParentRecipe { get; }
        IRecipeItemRepository RecipeItem { get; }
        IPackageItemRepository PackageItem { get; }
        IPackageParentRepository PackageParent { get; }
        IPackageRecipeRepository PackageRecipe { get; }
        IItemSourceRepository ItemSource { get; }
        IItemPackageSourceRepository ItemPackageSource { get; }
        IItemRecipeSourceRepository ItemRecipeSource { get; }
        ISessionRepository Session { get; }
        IOrderTransactionRepository OrderTransaction { get; }
        IStoreLocationRepository StoreLocation { get; }
        IStockRequestRepository StockRequest { get; }
        IStockLogRepository StockLog { get; }
        IDeductionLogRepository DeductionLog { get; }
        IPurchaseOrderRepository PurchaseOrder { get; }
        IPurchaseReceiptRepository PurchaseReceipt { get; }
        IItemRequestRepository ItemRequest { get; }
        IItemPurchaseRequestRepository ItemPurchaseRequest { get; }
        IItemPurchaseReceiptRepository ItemPurchaseReceipt { get; }
        IUnitOfMeasurementRelationshipRepository UnitOfMeasurementRelationship { get; }
        IItemStoreLocationRepository ItemStoreLocation { get; }
        IStockMovementLogRepository StockMovementLog { get; }
        IStockTransferRepository StockTransfer { get; }
        IItemStockTransferRepository ItemStockTransfer { get; }
        IStockTransferReceiptRepository StockTransferReceipt { get; }
        IStockTakeRepository StockTake { get; }
        IItemStockTakeRepository ItemStockTake { get; }
        IStockAdjustmentRepository StockAdjustment { get; }
        IRefundLogRepository RefundLog { get; }
        IRestaurantSettingRepository RestaurantSetting { get; }
        IPriceBookRepository PriceBook { get; }
        IItemLocationRepository ItemLocation { get; }
        IItemRevenueCenterRepository ItemRevenueCenter { get; }
        IClassRevenueCenterRepository ClassRevenueCenter { get; }
        IRevCenterAreaRepository RevCenterArea { get; }
        ITaxRevenueCenterRepository TaxRevenueCenter { get; }
        IItemComponentRepository ItemComponent { get; }
        IScheduledReportRepository ScheduledReport { get; }
        IScheduledReportCronManagerRepository ScheduledReportCronManager { get; }
        IScheduledReportCronRepository ScheduledReportCron { get; }
        IRoleClaimRepository RoleClaim { get; }
        ICustomClaimRepository CustomClaim { get; }
        IRoleRepository Role { get; }
        IPurchaseCostRepository PurchaseCost { get; }
        ICustomChannelRepository CustomChannel { get; }
        ICustomOrderChannelRepository CustomOrderChannel { get; }
        IChannelRevenueCenterRepository ChannelRevenueCenter { get; }
        IRecipeParentRepository RecipeParent { get; }
        IPromotionRepository Promotion { get; }
        IPromoItemRepository PromoItem { get; }
        IInventoryShiftRepository InventoryShift { get; }
        IShiftReportRepository ShiftReport { get; }
        IFoodCostRepository FoodCost { get; }
        IFoodCostReportRepository FoodCostReport { get; }
        ITransformationRepository Transformation { get; }
        IItemTransformationRepository ItemTransformation { get; }
        IChargeOrderRepository ChargeOrder { get; }
        IPackageRevenueCenterRepository PackageRevenueCenter { get; }
        IParentRevenueCenterRepository ParentRevenueCenter { get; }
        IBannerImagesRepository BannerImages { get; }
        IMobileImagesRepository MobileImages { get; }
        IFeatureItemsRepository FeatureItems { get; }
        ICustomerRepository Customer { get; }
        IFinalShiftRepository FinalShift { get; }
        INombaAccountRepository NombaAccount { get; }
        INombaRevenueCenterRepository NombaRevenueCenter { get; }
        IFlwRevenueCenterRepository FlwRevenueCenter { get; }
        IFinalCostRepository FinalCost { get; }
        IItemParentSourceRepository ItemParentSource { get; }
        IChargeSourceRepository ChargeSource { get; }
        IPriceListRepository PriceList { get; }
        IBlogRepository Blog { get; }
        INewsletterRepository Newsletter { get; }
        IShiftListRepository ShiftList { get; }
        IEmailListRepository EmailList { get; }
        IShiftItemRepository ShiftItem { get; }
        IDeviceTokenRepository DeviceToken { get; }
        ISlideImageRepository SlideImage { get; }
        IParentSlideImageRepository ParentSlideImage { get; }
        IPackageSlideImageRepository PackageSlideImage { get; }
        IItemClassSourceRepository ItemClassSource { get; }
        IChargeRevenueCenterRepository ChargeRevenueCenter { get; }
        IDiscountItemRepository DiscountItem { get; }
        IChargeServiceRepository ChargeService { get; }
        ILoyaltyRepository Loyalty { get; }
        ILoyaltyConfigRepository LoyaltyConfig { get; }
        ILoyaltyRevRepository LoyaltyRev { get; }
        IWhatsappAccountRepository WhatsappAccount { get; }
        IOrderLogRepository OrderLog { get; }
        IItemStockTransferReceiptRepository ItemStockTransferReceipt { get; }
        IItemLogRepository ItemLog { get; }
        IPayStackRevCenterRepository PayStackRevCenter { get; }
        IWemaRevCenterRepository WemaRevCenter { get; }
        IOpeningHoursRepository OpeningHours { get; }
        IEmbedlyRevCenterRepository EmbedlyRevCenter { get; }
        IItemComponentBodyRepository ItemComponentBody {get;}
        IStockTeamsRepository  StockTeams { get; }

        //IMapper mapper { get; }
        //void Save();
    }
}
