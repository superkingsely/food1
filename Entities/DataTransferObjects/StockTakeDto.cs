using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace Entities.DataTransferObjects
{
    public class AddStockTakeDto
    {
        [Required]
        public string StoreLocationId { get; set; }
        public string RestaurantId { get; set; }
        public string UserId { get; set; }
        //public string ExpenseAccount { get; set; }
        //public string Reference { get; set; }
        public DateTime? EffectiveDate { get; set; }
        //public bool InclQuantityOnHand { get; set; }
        public List<CreateItemStockTakeDto> Items { get; set; }
    }

    public class GetStockTakeDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }

        public string UserId { get; set; }
        public string User { get; set; }
        public string StoreLocationId { get; set; }
        public string StoreLocation { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectedBy { get; set; }   
        //public string ExpenseAccount { get; set; }
        //public string Reference { get; set; }
        public DateTime? EffectiveDate { get; set; }
        //public bool InclQuantityOnHand { get; set; }
        public DateTime? DateAccepted { get; set; }
        public DateTime? DateModified { get; set; }
        public DateTime DateCreated { get; set; }
        public string Status { get; set; }
        public List<GetItemStockTakeDto> Items { get; set; }
        public bool IsStockAdjusted { get; set; }
    }

    public class GetStockAdjustmentDto
    {
        public string Id { get; set; }
        public string StockTakeId { get; set; }
        public string Reason { get; set; }
        public DateTime DateCreated { get; set; }

    }

    public class UpdateStockTakeDto
    {
        [Required]
        public string RestaurantId { get; set; }
        [Required]
        public string StoreLocationId { get; set; }
       // public string ExpenseAccount { get; set; }
        //public string Reference { get; set; }
        public DateTime? EffectiveDate { get; set; }
        //public bool InclQuantityOnHand { get; set; }
        public List<UpdateItemStockTakeDto> Items { get; set; }
    }

    public class StockAdjustmentDto
    {
        public string StockTakeId { get; set; }
        public string Reason { get; set; }
        public List<UpdateItemStockTakeDto> Items { get; set; }

    }
}
