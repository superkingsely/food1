using System;
using System.ComponentModel.DataAnnotations;
using Entities.NonDbModels;

namespace Entities.DatabaseModels
{
    public class DiscountCode : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        [Required]
        public string Code { get; set; }

        public bool IsUsed { get; set; } = false;

        [Required]
        public decimal Value { get; set; }

        [Required]
        public string CreatedById { get; set; }
        public Staff CreatedBy { get; set; }

        public bool CanExpire { get; set; } = false;
        public DateTime? ExpiryDate { get; set; }

        public string DiscountType { get; set; }
        public string DiscountUse { get; set; }

        //public List<DiscountCodeUsage> DiscountCodeUsages { get; set; }
        public string DiscountUseType { get; set; }
        public decimal Amount { get; set; }
        public int LimitCount { get; set; }
        public int UseCountLimit { get; set; }
        public bool HasUseCountLimit { get; set; }
        public bool ItemDiscount { get; set; }
        public DiscountCodeOrder DiscountCodeOrder { get; set; }
        public string StaffName { get; set; }
        public List<DiscountItem> Items { get; set; }
    }

    public class DiscountCodeOrder : DbEntity
    {
        [Required]
        public string DiscountCodeId { get; set; }
        public DiscountCode DiscountCode { get; set; }

        [Required]
        public string OrderId { get; set; }
        public Order Order { get; set; }
        public decimal AmountPaid { get; set; }

    }

    public class DiscountItem : DbEntity
    {
        [Required]
        public string DiscountCodeId { get; set; }
        public DiscountCode DiscountCode { get; set; }

        //[Required]
        public string ItemId { get; set; }
        public Item Item { get; set; }

        public string ItemPackageId { get; set; }
        public ItemPackage ItemPackage { get; set; }
        public string ItemParentId { get; set; }
        public ItemParent ItemParent { get; set; }



    }



    public enum DiscountUseType
    {
        Percent,
        Amount, 
        MultiUse
    }

    // public class DiscountCodeUsage : BaseEntity
    // {
    //     public string OrderId { get; set; }
    //     public Order Order { get; set; }

    //     public string CodeId { get; set; }
    //     public DiscountCode Code { get; set; }

        
    // }
}

