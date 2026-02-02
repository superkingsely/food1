using System;

namespace Entities.DataTransferObjects.Integrations.Nomba
{
    public class InitialNombaTokenRequest
    {
        public string grant_type { get; set; }
        public string client_id { get; set; }
        public string client_secret { get; set; }
    }

    public class NombaToken
    {
        public string businessId { get; set; }
        public string access_token { get; set; }
        public string refresh_token { get; set; }
        public DateTime expiresAt { get; set; }
    }

    public class NombaSubAccounts
    {
        public string accountId { get; set; }
        public string accountName { get; set; }
        public List<Banks> banks { get; set; }
    }

    public class Banks
    {
        public string bankAccountNumber { get; set; }
        public string bankAccountName { get; set; }
        public string bankName { get; set; }

    }

    public class Data
    {
        public List<Results> results { get; set; }
    }

    public class Results
    {
        public string accountId { get; set; }
        public string email { get; set; }
        public string accountName { get; set; }
        public string address { get; set; }
    }

    public class NombaSubAccountResponse
    {
        public string description { get; set; }
        public Data data { get; set; }
      
    }


    public class InitializeNombaTransactionResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
        public string checkoutLink { get; set; }
        public string orderReference { get; set; }
    }
    

    public class InitializeNombaTransactionRequest
    {
        public NombaTransaction order { get; set; }
    }

    public class NombaTransaction
    {
        public string orderReference { get; set; }
        public string callbackUrl { get; set; } 
        public string customerEmail { get; set; } 
        public decimal amount { get; set; } 
        public string currency { get; set; } 
        public string customerId { get; set; }
        public string accountId { get; set; } 
        public NombaSplitRequest splitRequest { get; set; }
    }

    public class NombaSplitRequest
    {
        public string splitType { get; set; }
        public List<SplitList> splitList { get; set; }
    }

    public class SplitList
    {
        public string accountId { get; set; }
        public decimal value { get; set; }
    }

    public class NombaTransactionRequest
    {
        public string transactionRef { get; set; }
    }
    public class NombaTransactionResponse
    {
        public string code { get; set; }
        public string description { get; set; }
        public NombaTransactionDataResponse data { get; set; }
    }

    public class NombaTransactions
    {
        public NombaTransactionsPerCinema[] results { get; set; }
    }
    public class NombaTransactionsPerCinema
    {
        public string id { get; set; }
        public string status { get; set; }
        public string amount { get; set; }
        public string fixedCharge { get; set; }
        public string source { get; set; }
        public string type { get; set; }
        public string gatewayMessage { get; set; }
        public string customerBillerId { get; set; }
        public DateTime timeCreated { get; set; }
        public string paymentVendorReference { get; set; }
        public string userId { get; set; }
        public string posTid { get; set; }
        public string terminalId { get; set; }
        public string providerTerminalId { get; set; }
        public string rrn { get; set; }
        public string posSerialNumber { get; set; }
        public string stan { get; set; }
        public string posRrn { get; set; }
        public string merchantTxRef { get; set; }
        public string walletbalance { get; set; }
        public string billingVendorReference { get; set; }
    }
    public class NombaTransactionDataResponse
    {
        public NombaMetaData[] results { get; set; }
    }
    public class NombaMetaData
    {
        public string id { get; set; }
        public string status { get; set; }
        public decimal amount { get; set; }
        public string source { get; set; }
        public string type { get; set; }
        public string customerBillerId { get; set; }
        public string gatewayMessage { get; set; }
        public string timeCreated { get; set; }
    }
    public class NombaFetchAllAccountResponse
    {
        public string code { get; set; }
        public string description { get; set; }
        public NombaFetchAccountResponse data { get; set; }
    }
    public class NombaFetchAccountResponse
    {
        public NombaResultData[] results { get; set; }
    }

    public class NombaResultData
    {
        public DateTime createdAt { get; set; }
        public string accountId { get; set; }
        public string accountHolderId { get; set; }
        public string accountRef { get; set; }
        public string bvn { get; set; }
        public string status { get; set; }
        public string type { get; set; }
        public string accountName { get; set; }
        public string currency { get; set; }
    }

    public class NombaRequestBody
    {
        public string source { get; set; }
        public string status { get; set; }
        public string type { get; set; }

    }


}
