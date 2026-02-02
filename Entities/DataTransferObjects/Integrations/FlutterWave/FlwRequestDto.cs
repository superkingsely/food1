namespace Entities.DataTransferObjects.Integrations.FlutterWave
{

    public class FlwWebhookRequest
    {
        public string Event { get; set; }
        public FlwData Data { get; set; }
    }

    public class FlwData
    {
        public int Id { get; set; }
        public string Tx_ref { get; set; }
        public string Flw_ref { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public decimal Charged_amount { get; set; }
        public string Narration { get; set; }
        public string Status { get; set; }
        public FlwMeta Meta { get; set; }
    }

    public class FlwMeta
    {
        public string TransactionId { get; set; }
        public string ReferenceNumber { get; set; }
    }

    public class VerifyFlwTransactionDto
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public FlwData Data { get; set; }

    }

    public class InitiateFlwTransaction
    {
        public string Tx_ref { get; set; } // = Guid.NewGuid().ToString();
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Redirect_url { get; set; }
        public FlutterwaveCustomer Customer { get; set; }
        //public FlutterwaveMeta Meta { get; set; }
        public List<FlutterwaveSubaccount> Subaccounts { get; set; }
    }

    public class FlutterwaveSubaccount
    {
        public string Id { get; set; }
    }

    public class FlutterwaveCustomer
    {
        public string Email { get; set; }
        public string Name { get; set; }
        public string Phonenumber { get; set; }

    }

    public class InitializeFlwTransactionResponse
    {
        public bool status { get; set; }
        // public string message { get; set; }
        // public string checkoutLink { get; set; }
        public string link { get; set; }
        //public string reference { get; set; }
        // public string orderReference { get; set; }
        // public int amount { get; set; }
        // public string currency { get; set; }
        //public string status { get; set; }
        //public FlwInitData data { get; set;}
    }

    // public class FlwInitData
    // {
        
    //     public string link { get; set; }
    //     public string reference { get; set; }
    //     public int amount { get; set; }
    //     public string currency { get; set; }
    //     public string status { get; set; }
    // }


}