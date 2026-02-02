using Entities.DatabaseModels;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Repository
{
    public class RepositoryContext : IdentityDbContext<BaseUser>
    {
        public RepositoryContext(DbContextOptions options) : base(options)
        {

        }
        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // {
        //     optionsBuilder.ConfigureWarnings(warnings => warnings
        //         .Throw(RelationalEventId.MultipleCollectionIncludeWarning));
        // }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BaseUser>()
            .HasOne(c => c.Staff)
                .WithOne(c => c.User)
                .HasForeignKey<Staff>(c => c.UserId);
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BaseUser>()
            .HasOne(c => c.Admin)
                .WithOne(c => c.User)
                .HasForeignKey<Admin>(c => c.UserId);
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ScheduledReport>().HasIndex(c => c.CronName).IsUnique();

            // modelBuilder.Entity<Item>()
            // .HasIndex(o => o.RestaurantId);

            // modelBuilder.Entity<Item>()
            // .HasIndex(o => o.RestaurantId);

            // modelBuilder.Entity<ItemRevenueCenter>()
            // .HasIndex(o => o.RevenueCenterId); 

            // modelBuilder.Entity<ItemRevenueCenter>()
            // .HasIndex(o => o.ItemId);

            // modelBuilder.Entity<ItemOrder>()
            // .HasIndex(o => o.DateCreated);

            // modelBuilder.Entity<Order>()
            // .HasIndex(o => new { o.RestaurantId, o.Id });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(c => c.Id);
            });

            // Configure Loyalty entity and relationship
            modelBuilder.Entity<Loyalty>(entity =>
            {
                entity.HasKey(l => l.Id);

                // Configure one-to-one relationship
                entity.HasOne(l => l.Customer)
                      .WithOne(c => c.Loyalty)
                      .HasForeignKey<Loyalty>(l => l.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Ensure one loyalty record per customer
                //entity.HasIndex(l => l.CustomerId).IsUnique();
            });

            // var methodInfo = typeof(DbContextExtensions).GetMethod(nameof(DbContextExtensions.Year));
            // modelBuilder.HasDbFunction(methodInfo)
            //     .HasName("DATEPART")
            //     .HasSchema("")
            //     //.HasParameter("part")
            //     .HasParameter("date");

            // modelBuilder.Entity<DiscountCode>()
            //     .HasKey(c => c.Code);

            // modelBuilder.Entity<DiscountCode>()
            //     .HasKey(c => c.Id);
        }

        public DbSet<ChargeType> ChargeTypes { get; set; }
        public DbSet<ItemPreparationArea> ItemPreparationAreas { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<RestaurantSetting> RestaurantSettings { get; set; }
        public DbSet<RevenueCenter> RevenueCenters { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<ItemClass> ItemClasses { get; set; }
        public DbSet<ItemPurchase> ItemPurchases { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<OrderPaymentChannel> OrderPaymentChannels { get; set; }
        public DbSet<OrderCharge> OrderCharges { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<ItemOrder> ItemOrders { get; set; }
        public DbSet<ChargeOrder> ChargeOrders { get; set; }
        public DbSet<PaymentChannel> PaymentChannels { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<DiscountCode> DiscountCodes { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<UnitOfMeasurement> UnitOfMeasurements { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<VendorItems> VendorItems { get; set; }
        public DbSet<ItemPackage> ItemPackages { get; set; }
        public DbSet<ItemParent> ItemParents { get; set; }
        public DbSet<ItemParentBody> ItemParentBodies { get; set; }
        public DbSet<PackageItem> PackageItemss { get; set; }
        public DbSet<PackageParentItem> PackageParentItems { get; set; }
        public DbSet<Tax> Taxes { get; set; }
        public DbSet<ItemVendor> ItemVendors { get; set; }
        public DbSet<Source> Sources { get; set; }
        public DbSet<ItemSource> ItemSources { get; set; }
        public DbSet<ItemPackageSource> ItemPackageSources { get; set; }
        public DbSet<ItemParentSource> ItemParentSources { get; set; }
        public DbSet<ChargeSource> ChargeSources { get; set; }
        public DbSet<ItemRecipeSource> ItemRecipeSources { get; set; }
        public DbSet<ItemClassSource> ItemClassSources { get; set; }
        public DbSet<ItemRecipe> ItemRecipes { get; set; }
        public DbSet<RecipeItem> RecipeItems { get; set; }
        public DbSet<ParentRecipe> ParentRecipes { get; set; }
        public DbSet<OrderTransaction> Transactions { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<StoreLocation> Locations { get; set; }
        public DbSet<ItemStoreLocation> ItemStoreLocations { get; set; }
        public DbSet<StockRequest> StockRequests { get; set; }
        public DbSet<StockLog> StockLogs { get; set; }
        public DbSet<DeductionLog> DeductionLogs { get; set; }
        public DbSet<StockMovementLog> StockMovementLogs { get; set; }
        public DbSet<ItemRequest> ItemRequests { get; set; }
        public DbSet<ItemPurchaseRequest> ItemPurchaseRequests { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<PurchaseReceipt> PurchaseReceipts { get; set; }
        public DbSet<ItemPurchaseReceipt> ItemPurchaseReceipts { get; set; }
        public DbSet<UnitOfMeasurementRelationship> UnitOfMeasurementRelationships { get; set; }
        public DbSet<StockTransfer> StockTransfer { get; set; }
        public DbSet<ItemStockTransfer> ItemStockTransfers { get; set; }
        public DbSet<StockTransferReceipt> StockTransferReceipt { get; set; }
        public DbSet<ItemStockTransferReceipt> ItemStockTransferReceipts { get; set; }
        public DbSet<StockTake> StockTakes { get; set; }
        public DbSet<ItemStockTake> ItemStockTakes { get; set; }
        public DbSet<StockAdjustment> StockAdjustments { get; set; }
        public DbSet<RefundLog> RefundLogs { get; set; }
        public DbSet<ItemComponent> ItemComponents { get; set; }
        public DbSet<ItemRecipeComponent> ItemRecipeComponents { get; set; }
        public DbSet<PriceBook> PriceBooks { get; set; }
        public DbSet<PriceBookItem> PriceBookItems { get; set; }
        public DbSet<ItemPrice> ItemPrices { get; set; }
        public DbSet<RevCenterArea> PrepAreas { get; set; }
        public DbSet<RecipeArea> RecipeAreas { get; set; }
        public DbSet<RecipeRevenueCenter> RecipeRevCenters { get; set; }
        public DbSet<PackageRevenueCenter> PackageRevCenters { get; set; }
        public DbSet<ParentRevenueCenter> ParentRevCenters { get; set; }
        public DbSet<ClassRevenueCenter> ClassRevCenters { get; set; }
        public DbSet<TaxRevenueCenter> TaxRevCenters { get; set; }
        public DbSet<ChargeRevenueCenter> ChargeRevCenters { get; set; }
        public DbSet<ScheduledReport> ScheduledReports { get; set; }
        public DbSet<ScheduledReportCron> ScheduledReportCrons { get; set; }
        public DbSet<ScheduledReportCronManager> ScheduledReportCronManagers { get; set; }
        //public DbSet<CustomRole> CustomRoles { get; set; }
        public DbSet<CustomClaim> Claims { get; set; }
        public DbSet<RoleClaim> RolesClaims { get; set; }
        public DbSet<UserRole> FERoles { get; set; }
        public DbSet<PurchaseCost> PurchaseCosts { get; set; }
        public DbSet<CustomChannel> CustomChannels { get; set; }
        public DbSet<ChannelRevenueCenter> ChannelRevenueCenters { get; set; }
        public DbSet<CustomOrderChannel> CustomOrderChannels { get; set; }
        public DbSet<RecipeParent> RecipeParents { get; set; }
        public DbSet<InventoryShift> InventoryShifts { get; set; }
        public DbSet<ShiftReport> ShiftReports { get; set; }
        public DbSet<FinalShift> FinalShifts { get; set; }
        public DbSet<FoodCost> FoodCosts { get; set; }
        public DbSet<FoodCostReport> FoodCostReports { get; set; }
        public DbSet<FinalCost> FinalCosts { get; set; }

        //public DbSet<Promotion> Promotions { get; set;}
        //public DbSet<PromoItem> PromoItems { get; set;}
        public DbSet<Transformation> Transformations { get; set; }
        public DbSet<ItemTransformation> ItemTransformations { get; set; }
        public DbSet<BannerImages> BannerImages { get; set; }
        public DbSet<MobileImages> MobileImages { get; set; }
        public DbSet<FeatureItems> FeatureItems { get; set; }
        public DbSet<NombaAccount> NombaAccounts { get; set; }
        public DbSet<NombaRevenueCenter> NombaRevenueCenters { get; set; }
        public DbSet<FlwRevenueCenter> FlwRevenueCenters { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<PriceList> PriceLists { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Newsletter> Newsletters { get; set; }
        public DbSet<EmailList> EmailLists { get; set; }
        public DbSet<ShiftList> ShiftLists { get; set; }
        public DbSet<ShiftItem> ShiftItems { get; set; }
        public DbSet<DeviceToken> DeviceTokens { get; set; }
        public DbSet<SlideImage> SlideImages { get; set; }
        public DbSet<PackageSlideImage> PackageSlideImages { get; set; }
        public DbSet<ParentSlideImage> ParentSlideImages { get; set; }
        public DbSet<DiscountItem> DiscountItems { get; set; }
        public DbSet<Loyalty> Loyalties { get; set; }
        public DbSet<LoyaltyConfig> LoyaltyConfigs { get; set; }
        public DbSet<LoyaltyRev> LoyaltyRevs { get; set; }
        public DbSet<WhatsappAccount> WhatsappAccounts { get; set; }
        public DbSet<OrderLog> OrderLogs { get; set; }
        public DbSet<ItemLog> ItemLogs { get; set; }
        public DbSet<PayStackRevCenter> PayStackRevCenters { get; set; }
        public DbSet<WemaRevCenter> WemaRevCenters { get; set; }
        public DbSet<WemaSplitCode> WemaSplitCodes { get; set; }
        public DbSet<OpeningHours> OpeningHours { get; set; }
        public DbSet<EmbedlyRevCenter> EmbedlyRevCenters { get; set; }

    }
}
