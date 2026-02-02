namespace Entities.DataTransferObjects
{
    public class AddWhatsappAccountDto
    {
        public string RestaurantId { get; set; }
        public string BusinessId { get; set; }
        public string BusinessToken { get; set; }
        public string PhoneNumberId { get; set; }

        //Whatsapp Phone Number
        public string PhoneNumber { get; set; }

        //Whatsapp 2FA Pin
        public string Pin { get; set; }
        public string WabaId { get; set; }
        public string Code { get; set; }
        public string AppId { get; set; }

        // public string Client_Id { get; set; }
        // public string Client_Secret { get; set; }
    }

    public class GetWhatsappAccountDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string BusinessId { get; set; }
        public string PhoneNumberId { get; set; }
        public string PhoneNumber { get; set; }
        public bool WhatsappEnabled { get; set;}
        public string WabaId { get; set; }
        public string Business_Token { get; set; }
        public string Client_Id { get; set; }
        public string Client_Secret { get; set; }
    }
}
