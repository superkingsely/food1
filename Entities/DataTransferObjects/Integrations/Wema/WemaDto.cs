using System;

namespace Entities.DataTransferObjects.Integrations.Wema
{
    public class InitializeWemaTransactionRequest
    {
        public string BusinessId { get; set; }
        public string Currency { get; set; }
        public string OrderId { get; set; }
        public string Description { get; set; }
        public string Channel { get; set; }
        public int Amount { get; set; }
        public WemaCustomer Customer { get; set; }
        public string SubBusinessCode { get; set; }
    }

    public class WemaCustomer
    {
        public string Email { get; set; }
        public string Phone { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public WemaMetadata Metadata { get; set; }

    }

    public class WemaMetadata
    {
        public string SplitCode { get; set; }
        public string ID { get; set; }


    }

    public class InitializeWemaTransactionResponse
    {
        public string Id { get; set; }
        public string MerchantId { get; set; }
        public string VirtualBankCode { get; set; }
        public string VirtualBankAccountNumber { get; set; }
        public string BusinessBankAccountNumber { get; set; }
        public string BusinessBankCode { get; set; }
        public string TransactionId { get; set; }
        public string Status { get; set; }
        public DateTime ExpiredAt { get; set; }
        public string SettlementType { get; set; }
        public DateTime CreatedAt { get; set; }
        public string BusinessId { get; set; }
        public int Amount { get; set; }
        public string Currency { get; set; }
        public string OrderId { get; set; }
        public string Description { get; set; }
        public string SubBusinessCode { get; set; }
        public WemaCustomer Customer { get; set; }
    }


    public class VerifyWemaTransactionResponse
    {
        public int Amount { get; set; }
        public string Description { get; set; }
        public int PaymentMethodId { get; set; }
        public string SettlementId { get; set; }
        public VerifyCustomer Customer { get; set; }
        public string Status { get; set; }
        public string OrderId { get; set; }


    }

    public class VerifyCustomer
    {
        public string TransactionId { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Metadata Metadata { get; set; }

    }
}