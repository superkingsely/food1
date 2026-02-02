using System;
using Entities.DatabaseModels;
using Entities.NonDbModels;
using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
	public class AddDiscountCodeDto
	{
        public string RestaurantId { get; set; }
        public string Code { get; set; }

        public decimal Value { get; set; }
        public decimal Amount { get; set; }

        public string CreatedById { get; set; }
        public string DiscountUseType { get; set; }

        public bool CanExpire { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public string DiscountType { get; set; }
        public string StaffName { get; set; }
        //public string DiscountValidity { get; set; }
        //public int LimitCount { get; set; }
        public int UseCountLimit { get; set; }
        public bool HasUseCountLimit { get; set; }
        public bool ItemDiscount { get; set; }
        public List<AddDiscountItems> Items { get; set; } 
    }

    public class GetDiscountCodeDto
    {
        public string Id {get; set;}
        public string RestaurantId { get; set; }
        public string RestaurantName { get; set; }
        public string Code { get; set; }

        public bool IsUsed { get; set; } 

        public decimal Value { get; set; }
        public decimal Amount { get; set; }

        public string CreatedById { get; set; }
        public string CreatedBy { get; set; }
        //public string AdminName {get; set; }
        public string StaffName { get; set; }

        public bool CanExpire { get; set; } 

        public DateTime? ExpiryDate { get; set; }

        public string DiscountType { get; set; }
        public string DiscountUseType { get; set; }
        public int LimitCount { get; set; }
        public int UseCountLimit { get; set; }
        public bool HasUseCountLimit { get; set; }
        public List<GetDiscountItems> Items { get; set; }
        public bool ItemDiscount { get; set; }

        public bool IsActive {get; set;}
        //public GetAdminSummary Admin { get; set; }
    }

    public class EditDiscountCodeDto
    {
        public string Code { get; set; }
        public decimal Value { get; set; }
        public decimal Amount { get; set; }
        public bool CanExpire { get; set; } 
        public DateTime? ExpiryDate { get; set; }
        public int UseCountLimit { get; set; }
        public bool HasUseCountLimit { get; set; }
        public bool ItemDiscount { get; set; }
        public List<AddDiscountItems> Items { get; set; }

        
    }


    public class GetAdminSummary
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class CheckDiscountCodeValidity
    {
         public string Id { get; set; }
        public string Code { get; set; }
        public decimal Value { get; set; }
        public string DiscountType { get; set; }
        public bool IsValid { get; set; }
    }

    public class AddDiscountItems
    {
        public string ItemId { get; set; }
        public string ItemPackageId { get; set; }
        public string ItemParentId { get; set; }
        //public string Name { get; set; }
    }

    public class GetDiscountItems
    {
        public string ItemId { get; set; }
        public string Item { get; set; }
        public string ItemPackageId { get; set; }
        public string ItemPackage { get; set; }
        public string ItemParentId { get; set; }
        public string ItemParent { get; set; }
        //public string Name { get; set; }
    }

   
}

