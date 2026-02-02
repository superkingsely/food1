using System;

namespace Entities.DataTransferObjects.Integrations.Embedly
{
    public class CheckOutWalletDto
    {
        public string OrganizationId { get; set; }
        public decimal ExpectedAmount { get; set; }
        public string OrganizationPrefixMappingId { get; set; }
        public int ExpiryDurationMinutes { get; set; } = 30;
       
    }

    public class Checkout
    {
        public CheckOutWalletResponse Data { get; set; }
    }

    public class CheckOutWalletResponse
    {
        public int statusCode { get; set; }
        public string message { get; set; }
        public CheckoutData data { get; set; }
       
    }

    public class CheckoutData
    {
        public string id { get; set; }
        public string walletNumber { get; set; }
        public string organizationId { get; set; }
        public string walletName { get; set; }
        public string status { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime expiresAt { get; set; }
        public DateTime? ReactivatedAt { get; set; }
        public decimal ExpectedAmount { get; set; }
        public string CheckoutRef { get; set; }
       
    }

    public class InterBankTransferRequestDto
    {
        public string destinationBankCode { get; set; }
        public string destinationAccountNumber { get; set; }
        public string destinationAccountName { get; set; }
        public string sourceAccountNumber { get; set; }
        public string sourceAccountName { get; set; }
        public string remarks { get; set; }
        public decimal amount { get; set; }
        public string currencyId { get; set; }
    }

    public class InterBankTransferResponseDto
    {
        public string data { get; set; }
        public string statusCode { get; set; }
        public string code { get; set; }
        public string message { get; set; }
        public bool succeded { get; set; }
    }

    public class GetBankAndCodeResponse
    {
        public string bankName { get; set; }
        public string bankCode { get; set; }
    }
}