using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
    public class RefundDto
    {
        public string Reason { get; set; }
        public string RefundedByUserId { get; set; }
        //public string SupplimentaryOrderId { get; set; }
    }

    public class GetRefundDto
    {
        //public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }

        public string OrderId { get; set; }
        // public string NewOrderId { get; set; }
        // public string SupplimentaryOrderId { get; set; }

        public string RefundedByUserId { get; set; }
        public string RefundedByUser { get; set; }
        //public GetSimplifiedUserDto RefundedByUser { get; set; }

        public decimal Amount { get; set; }

        public string Reason { get; set; }
        public DateTime OrderDate { get; set; }

        public DateTime DateCreated { get; set; }
    }

    public class RefundItemDto
    {
        public string ItemOrderId { get; set; }
        public int Quantity { get; set; }
    }
}
