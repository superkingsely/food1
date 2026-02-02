namespace Entities.DataTransferObjects
{
    public class WebhookDto
    {
        public string Event { get; set; }
        public PaystackData Data { get; set; }
    }

    public class PaystackData
    {
        public string Domain { get; set; }
        public string Reference { get; set; }
        public string request_code { get; set; }
        public string Status { get; set; }
        public Metadata Metadata { get; set; }
    }

    public class Metadata
    {
        public string TransactionId { get; set; }
    }

    public class PaystackWebhookEvents
    {
        public const string SUCCESS = "charge.success";
        public const string PAYMENTREQUESTSUCCESS = "paymentrequest.success";
    }

    public class AssignWebhookEvents
    {
        public const string SUCCESS = "dedicatedaccount.assign.success";
        public const string PAYSUCCESS = "charge.success";
        
    }

    public enum WebhookType
    {
        Transaction, Subscription
    }

    public class NombaWebhookEvents
    {
        public const string SUCCESS = "payment_success";
    }

    public class EmbedlyWebhookEvents
    {
        public const string SUCCESS = "checkout.payment.success";
    }
    
    public class NombaWebHookDto
    {
        public string event_type { get; set; }
        public string requestId { get; set; }
        public NombaEventData data { get; set; }
    }

    public class NombaEventData
    {
        public NombaDataCustomer customer { get; set; }
        public NombaDataTransaction transaction { get; set; }
        public NombaDataOrder order { get; set; }
    }
    public class NombaDataCustomer
    {
        public string billerId { get; set; }
        public string productId { get; set; }
    }
    public class NombaDataTransaction
    {
        public string transactionId { get; set; }
        public decimal transactionAmount { get; set; }
    }

    public class NombaDataOrder
    {
        public string orderReference { get; set; }
        public string callBackUrl { get; set; }
        public string customerEmail { get; set; }
        public decimal amount { get; set; }
        public string currency { get; set; }
        public string customerId { get; set; }
    }

    public class AssignWebhook
    {
        public string Event { get; set; }
        public AssignData Data { get; set; }
    }

    public class AssignData
    {
        public string Reference { get; set; }
        public AssignedCustomerDto Customer { get; set; }
        public DedicatedAccount Dedicated_account { get; set; }

    }
    
    public class AssignedCustomerDto
    {
        public int Id { get; set; }
        public string First_name { get; set; }
        public string Last_name { get; set; }
        public string Email { get; set; }
        public string Customer_code { get; set; }
        public string Phone { get; set; }
    }

    public class DedicatedAccount
    {
        public string Account_name { get; set; }
        public string Account_number { get; set; }
        public bool Assigned { get; set; }
        public string Currency { get; set; }
        public bool Active { get; set; }
    }

    public class EmbedlyWebhookDto
    {
        public string Event { get; set; }
        public EmbedlyWebhookData Data { get; set; }
    }

    public class EmbedlyWebhookData
    {
        public string transactionId { get; set; }
        public string walletId { get; set; }
        public string checkoutRef { get; set; }
        public decimal amount { get; set; }
        public string status { get; set; }
        public string message { get; set; }
        public string senderAccountNumber { get; set; }
        public string senderName { get; set; }
        public string senderBankCode { get; set; }
        public string recipientAccountNumber { get; set; }
        public string recipientName { get; set; }
        public string reference { get; set; }
        public DateTime createdAt { get; set; }
       
    }

}
    

