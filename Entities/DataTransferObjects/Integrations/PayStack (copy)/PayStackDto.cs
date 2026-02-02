namespace Entities.DataTransferObjects.Integrations.PayStack
{
    public class PayStackOrderResponse
    {
        public string OrderId { get; set; }
        //public bool PaymentCompleted { get; set; }
        public string message { get; set; }
        public string checkoutLink { get; set; }
        public string orderReference { get; set; }
        public string paymentAccount { get; set; }
        public string bankName { get; set; }
        public decimal expectedAmount { get; set; }
        public string accountName { get; set; }
    }
    public class PaymentRequest
    {
        public string Email { get; set; }
        public int Amount { get; set; }
        public string Currency { get; set; }
        public string Subaccount { get; set; }
        public string callback_url { get; set; }
        public Metadata Metadata { get; set; }

    }

    public class AssignDVA
    {
        public string Email { get; set; }
        public string First_name { get; set; }
        public string Middle_name { get; set; }
        public string Last_name { get; set; }
        public string Phone { get; set; }
        public string Preferred_bank { get; set; }
        public string Country { get; set; }
        
        public string Subaccount { get; set; }
        public string Split_code { get; set; }
    }

    public class PaymentResponse
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public string authorization_url { get; set; }
        public string reference { get; set; }
        public string access_code { get; set; }

    }

    public class AssignResponse
    {
        public bool Status { get; set; }
        public string Message { get; set; }

    }

    public class VerifyResponse
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public Data Data { get; set; }

    }

    public class Data
    {
        public string Status { get; set; }
        public string Reference { get; set; }
        public int Amount { get; set; }
        public string Channel { get; set; }
        public string Currency { get; set; }

    }

    public class PayMeta
    {
        public string TransactionId { get; set; }
        public string ReferenceNumber { get; set; }
    }

    public class PayData
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public string Reference { get; set; }
        public string Amount { get; set; }
        public string Currency { get; set; }
        public decimal Charged_amount { get; set; }
        public string Email { get; set; }

        public PayMeta MetaData { get; set; }
    }

    public class PayWebhookRequest
    {
        public string Event { get; set; }
        public PayData Data { get; set; }
    }

    public class PaystackCustomerResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public PaystackCustomerData Data { get; set; }
    }

    public class PaystackCustomerData
    {
        public DedicatedAccount Dedicated_account { get; set; }
    }

    public class DedicatedAccount
    {
        public string Account_name { get; set; }
        public string Account_number { get; set; }
        public bool Assigned { get; set; }
    }

    public class Bank
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public string Slug { get; set; }
    }

}