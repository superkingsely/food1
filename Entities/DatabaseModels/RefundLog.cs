using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class RefundLog : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public string OrderId { get; set; }
        public Order Order { get; set; }

        public string NewOrderId { get; set; }
        public Order NewOrder { get; set; }

        public string SupplimentaryOrderId { get; set; }
        public Order SupplimentaryOrder { get; set; }

        public string RefundedByUserId { get; set; }
        public BaseUser RefundedByUser { get; set; }

        public decimal Amount { get; set; }

        public string Reason { get; set; }
        public DateTime OrderDate { get; set; }

        public RefundLog(string restaurantId, string orderId, string refundedById, decimal amount, string reason, string newOrderId, DateTime orderDate, string supplimentaryOrderId = null)
        {
            OrderId = orderId;
            SupplimentaryOrderId = supplimentaryOrderId;
            NewOrderId = newOrderId;
            RestaurantId = restaurantId;
            RefundedByUserId = refundedById;
            Amount = amount;
            Reason = reason;
            OrderDate = orderDate;
        }

        public RefundLog()
        {
        }
    }
}
