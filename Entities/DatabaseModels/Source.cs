using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class Source : DbEntity
    {
        public string Name { get; set; }
      

    }

    public class ChargeSource : DbEntity
    {
        public OrderCharge OrderCharge {get; set; }
        public string OrderChargeId {get; set; }
        public Source Source { get; set;}
        [Required]
        public string SourceId { get; set; }
      

    }


    public enum Sources
    {
        Web,
        POS,
        CallCenter,
        Whatsapp
        

    }
}
