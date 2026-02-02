using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class WhatsappAccount : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string BusinessId { get; set; }
        public string PhoneNumberId { get; set; }
        public string WabaId { get; set; }
        public string Code { get; set; }
        public string Business_Token { get; set; }
        public string Client_Id { get; set; }
        public string Client_Secret { get; set; }
        

    }
}


