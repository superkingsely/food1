using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace Entities.DataTransferObjects
{

    public class AddToCatalogDto
    {
        public string RetailerId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string Category { get; set; }
        public decimal SalePrice { get; set; }
        public string Availability { get; set; }
        public string Status { get; set; }
        public string Subcategory { get; set; }
        public List<string> RevenueCenterIds { get; set; }
    }

    public class OnboardRestaurantDto
    {
        public string RestaurantId { get; set; }
        public string BusinessId { get; set; }
        public string BusinessName { get; set; }
        public string PhoneNumberId { get; set; }
        public string WabaId { get; set; }
        public string SourceId { get; set; }
        public string Code { get; set; }
        public string CustomChannelId { get; set; }
        //public string AppId { get; set; }

    }

    public class WhatsappResponseDto
    {
        public string Message { get; set; }
        public bool Success { get; set; }
    }

    public class FetchTemplateResponseDto
    {
        public string TemplateName { get; set; }
        public int ParameterCount { get; set; }
        public BodyParameters Body { get; set; }
    }

    public class BodyParameters
    {
        public string Text { get; set; }
        public List<string> Examples { get; set; } = new List<string>();
    }


    public class GetTokenResponseDto
    {
        public string Business_Token { get; set; }

    }

    public class RegisterPhoneNumber
    {
        public string PhoneNumber { get; set; }
        public string Pin { get; set; }

    }

    public class AddWhatsappFeatureItems
    {
        public List<string> RetailerIds { get; set; }
        
    }
    


    

}
