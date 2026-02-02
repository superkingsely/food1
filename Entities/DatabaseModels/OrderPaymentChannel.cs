using System.ComponentModel.DataAnnotations;
using Entities.NonDbModels;

namespace Entities.DatabaseModels
{
    public class OrderPaymentChannel : DbEntity
    {
        public decimal AmountPaid { get; set; }

        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        // [Required]
        public string OrderId { get; set; }
        public Order Order { get; set; }
        public string Channel { get; set; }

        //[Required]
        public string TransactionId { get; set; }
        public OrderTransaction Transaction { get; set; }

        public string TransactionType { get; set; }

    }

    public class PaymentChannel : DbEntity
    {
        public decimal AmountPaid { get; set; }

        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public string Channel { get; set; }

        [Required]
        public string OrderId { get; set; }
        public Order Order { get; set; }

        [Required]
        public string OrderPaymentChannelId { get; set; }
        public OrderPaymentChannel OrderPaymentChannel { get; set; }

    }
}
