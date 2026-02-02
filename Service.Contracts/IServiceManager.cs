namespace Service.Contracts
{
    public interface IServiceManager
    {
        IRestaurantService RestaurantService { get; }
        IRestaurantSettingService RestaurantSettingService { get; }
        IRevenueCenterService RevenueCenterService { get; }
        ITableService TableService { get; }
        IStaffService StaffService { get; }
        IItemPreparationAreaService ItemPreparationAreaService { get; }
        IChargeTypeService ChargeTypeService { get; }
        IItemClassService ItemClassService { get; }
        IItemPurchaseService ItemPurchaseService { get; }
        IItemPackageService ItemPackageService { get; }
        IItemParentService ItemParentService { get; }
        IItemService ItemService { get; }
        IOrderChargeService OrderChargeService { get; }
        IOrderPaymentChannelService OrderPaymentChannelService { get; }
        IOrderService OrderService { get; }
        IUserService UserService { get; }
        IDiscountCodeService DiscountCodeService { get; }
        IAdminService AdminService { get; }
        IReservationService ReservationService { get; }
        IUnitOfMeasurementService UnitOfMeasurementService { get; }
        IVendorService VendorService { get; }
        ITaxService TaxService { get; }
        ISourceService SourceService { get; }
        IItemRecipeService ItemRecipeService { get; }
        IReportService ReportService { get; }
        IReportServiceV2 ReportServiceV2 { get; }
        ISessionService SessionService { get; }
        IClaimService ClaimService { get; }
        IStoreLocationService StoreLocationService { get; }
        IItemStoreLocationService ItemStoreLocationService { get; }
        IStockRequestService StockRequestService { get; }
        IStockLogService StockLogService { get; }
        IStockMovementLogService StockMovementLogService { get; }
        IPurchaseOrderService PurchaseOrderService { get; }
        IPurchaseReceiptService PurchaseReceiptService { get; }
        IUnitOfMeasurementRelationshipService UnitOfMeasurementRelationshipService { get; }
        IStockTransferService StockTransferService { get; }
        IStockTransferReceiptService StockTransferReceiptService { get; }
        IStockTakeService StockTakeService { get; }
        ICommsService CommsService { get; }
        IItemOrderService ItemOrderService { get; }
        IPriceBookService PriceBookService { get; }
        IMosaicService MosaicService { get; }
        IDeductionLogService DeductionLogService { get; }
        ICommunicationService CommunicationService { get; }
        IScheduledReportService ScheduledReportService { get; }
        IScheduledReportCronManagerService ScheduledReportCronManagerService { get; }
        IRazorViewService RazorViewService { get; }
        IBondService BondService { get; }
        IRoleService RoleService { get; }
        ICustomChannelService CustomChannelService { get; }
        IPromotionService PromotionService { get; }
        IInventoryShiftService InventoryShiftService { get; }
        IFoodCostService FoodCostService { get; }
        ITransformationService TransformationService { get; }
        ICustomerService CustomerService { get; }
        IPayStackService PayStackService { get; }
        IPaymentService PaymentService { get; }
        INombaService NombaService { get; }
        INombaAccountService NombaAccountService { get; }
        IOrderEmailService OrderEmailService { get; }
        IPriceListService PriceListService { get; }
        IShiftListService ShiftListService { get; }
        IBlogService BlogService { get; }
        INewsletterService NewsletterService { get; }
        INotificationService NotificationService { get; }
        IDbDiagnosticService DbDiagnosticService { get; }
        IFlutterWaveService FlutterWaveService { get; }
        ILoyaltyService LoyaltyService { get; }
        IOrderNotificationService OrderNotificationService { get; }
        IWhatsappService WhatsappService { get; }
        IWhatsappBusinessService WhatsappBusinessService { get; }
        IWhatsappAccountService WhatsappAccountService { get; }
        IOrderLogService OrderLogService { get; }
        IItemLogService ItemLogService { get; }
        IWhatsappNotifService WhatsappNotifService { get; }
        IWemaService WemaService { get; }
        IEmbedlyService EmbedlyService { get; }
        IChowdeckService ChowdeckService { get; }
        IEmbedlyPayoutService EmbedlyPayoutService { get; }


    }
}
