using System.ComponentModel.DataAnnotations;
using Entities.NonDbModels;

namespace  Entities.DatabaseModels
{
    public class OrderTransaction : DbEntity
        {
            public string Description { get; set; }
            public string RestaurantId { get; set; }
            public Restaurant Restaurant { get; set; }
            public string RevenueCenterId { get; set; }
            public RevenueCenter RevenueCenter { get; set; }
            public string ReferenceNumber { get; set; }
            public decimal Amount { get; set; }
            public DateTime? DateCompleted { get; set; }
            public bool IsCompleted { get; set; } = false;
            public TransactionStatus TransactionStatus { get; set; } = TransactionStatus.Pending;
            public string TransactionType { get; set; }
            //public string Channel { get; set; }
            public List<OrderPaymentChannel> TransactionChannels { get; set; }
            public string SourceId { get; set; }
            public Source Source { get; set; }
        }

        public enum TransactionStatus
        {
            Pending, Completed, Failed
        }

        public enum TransactionType
        {
            Debit, Credit
        }
}