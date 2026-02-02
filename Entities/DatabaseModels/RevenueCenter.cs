using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class RevenueCenter : DbEntity
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public string Logo { get; set; }
        public string PhoneNumber { get; set; }
        public string State { get; set; }
        public string Address { get; set; }
        public string PickUpAddress { get; set; }
        public bool PickupAvailable {get; set;}
        public bool StockControl { get; set; } = false;
        public bool Packaging {get; set;}
        public string PayoutAccountNumber { get; set; }
        public string PayoutBankCode { get; set; }
        public string SourceAccountNumber { get; set; }
        public string SourceAccountName { get; set; }
        public string PayoutBankName { get; set; }
        public List<DeviceToken> DeviceTokens { get; set; }
        //public string ReceiptPrinter { get; set; }

        //public List<RevCenterArea> PreparationAreas { get; set; }
    }

    public class TaxRevenueCenter : DbEntity
    {
        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        public string TaxId { get; set; }
        public Tax Tax { get; set; }

    }

    public class ChargeRevenueCenter : DbEntity
    {
        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        public string OrderChargeId { get; set; }
        public OrderCharge OrderCharge { get; set; }

    }

    public class ClassRevenueCenter : DbEntity
    {
        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        public string ItemClassId { get; set; }
        public ItemClass ItemClass { get; set; }

    }

    public class ItemRevenueCenter : DbEntity
    {
        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        public string ItemId { get; set; }
        public Item Item { get; set; }

        // Selling Price Of The Item
        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }
    }

    public class PackageRevenueCenter : DbEntity
    {
        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        public string ItemPackageId { get; set; }
        public ItemPackage ItemPackage { get; set; }

        // Selling Price Of The Item
        public decimal Price { get; set; }
    }

    public class ParentRevenueCenter : DbEntity
    {
        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        public string ItemParentId { get; set; }
        public ItemParent ItemParent { get; set; }

        // Selling Price Of The Item
        public decimal Price { get; set; }
    }

    public class RecipeRevenueCenter : DbEntity
    {
        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        public string ItemRecipeId { get; set; }
        public ItemRecipe ItemRecipe { get; set; }

        // Selling Price Of The Item
        public decimal Price { get; set; }
    }

    //Nomba Sub Accounts
    public class NombaRevenueCenter : DbEntity
    {
        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        public string NombaAccountId { get; set; }
        public NombaAccount NombaAccount { get; set; }
        public string SubAccountId { get; set;}

    }

    //Flw SubAccounts
    public class FlwRevenueCenter : DbEntity
    {
        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        public string NombaAccountId { get; set; }
        public NombaAccount NombaAccount { get; set; }
        public string SubAccountId { get; set; }

    }

    //PayStack SubAccounts
    public class PayStackRevCenter : DbEntity
    {
        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        public string NombaAccountId { get; set; }
        public NombaAccount NombaAccount { get; set; }
        public string SubAccountId { get; set; }

    }

    //Embedly Accounts
    public class EmbedlyRevCenter : DbEntity
    {
        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }
        public string NombaAccountId { get; set; }
        public NombaAccount NombaAccount { get; set; }
        public string OrganizationMappingId { get; set; }
    }

    //Wema Accounts
    public class WemaRevCenter : DbEntity
    {
        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }
        public string NombaAccountId { get; set; }
        public NombaAccount NombaAccount { get; set; }
        public string BusinessId { get; set; }
        public string MerchantId { get; set; }
        public string SubBusinessCode { get; set; }
        public WemaSplitCode SplitCodes { get; set; }
    }

    public class WemaSplitCode : DbEntity
    {
        [Required]
        public string WemaRevCenterId { get; set; }
        public WemaRevCenter WemaRevCenter { get; set; }
        public string SplitCodeHigh { get; set; }
        public string SplitCodeLow { get; set; }
    }
}
