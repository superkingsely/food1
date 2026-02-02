using System;

namespace Entities.DataTransferObjects.Integrations.ChowDeck
{
      public class GetDeliveryFee
    {
        public string source_address_string { get; set; }
        public string destination_address_string { get; set; }
        public int estimated_order_amount { get; set; }
        public SourceAddress source_address { get; set; }
        public DestinationAddress destination_address { get; set; }
       
    }
    public class GetDeliveryFeeDto
    {
         public int id { get; set; }
        public int total_amount { get; set; }
        public int service_amount { get; set; }
        public int delivery_amount { get; set; }
        public int safety_fee { get; set; }
       
    }

    public class SourceAddress
    {
        public decimal latitude { get; set; }
        public decimal longitude { get; set; }
    }

     public class DestinationAddress
    {
        public decimal latitude { get; set; }
        public decimal longitude { get; set; }
    }
}