using System;

namespace Entities.DataTransferObjects.Integrations.ChowDeck
{
    public class CreateDeliveryDto
    {
       public int fee_id { get; set; }   
       public string item_type { get; set; }
       public string user_action { get; set; }
       public string reference { get; set; }
       public int estimated_order_amount { get; set; }
       public string customer_delivery_note { get; set; }
        public SourceContact source_contact { get; set; }
        public DestinationContact destination_contact { get; set; }

    }

    public class DestinationContact
    {
        public string name { get; set; }
        public string phone { get; set; }
        public string country_code { get; set; }
        public string email { get; set; }
    }

    public class SourceContact
    {
        public string name { get; set; }
        public string phone { get; set; }
        public string country_code { get; set; }
        public string email { get; set; }
    }

    public class CreateDeliveryResponseDto
    {
        public int id { get; set; }
        public string reference { get; set; }
        public int delivery_price { get; set; }
        public string status { get; set; }
        public bool made_payment { get; set; } 
      
    }


}