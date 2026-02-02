using System.ComponentModel.DataAnnotations;
using Microsoft.Net.Http.Headers;

namespace Entities.DataTransferObjects.Integrations.Bond
{
    public class CreateCustomerDto 
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        //public string MerchantId { get; set; }
        
    }

    public class CreateMerchantDto 
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Bvn { get; set; }
        public string BusinessName { get; set; }
        public string Nin { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public string Dob { get; set; }
        //mpublic string MerchantId { get; set; }
        
    }

    public class CreateCustomerResponseDto 
    {
        public Body Content { get; set; }
        public bool IsSuccess { get; set; }
        public bool HasError { get; set; }
        //public ErrorContent Error { get; set; }
        public string ErrorMessage{ get; set; }
        public string Message { get; set; }
        
    }
    

    public class BondResponseDto 
    {
        //public Body Content { get; set; }
        public bool IsSuccess { get; set; }
        public bool HasError { get; set; }
        //public ErrorContent Error { get; set; }
        public string ErrorMessage{ get; set; }
        public string Message { get; set; }
        
    }

    public class Body
    {
        public string FullName { get; set;}
        public string Points { get; set; }
        public string MembershipId{ get; set; }
        public string Phone { get; set; }
        public string Email { get; set;}
        public string WalletBalance { get; set; }
        public string Uid { get; set; }
        public string CustomerId { get; set; }

    }

    public class ErrorContent
    {
        public bool HasError { get; set;}
        public string ErrorMessage { get; set; }
        public bool IsSuccess { get; set; }
    }

    	// responseAsString	"{\"content\":null,\"error\":null,\"hasError\":true,\"errorMessage\":\"This customer is already registered with this merchant\",\"message\":\"\",\"requestId\":\"\",\"isSuccess\":false,\"requestTime\":\"2024-05-05T09:45:41.7415501Z\",\"responseTime\":\"2024-05-05T09:45:41.7728004Z\"}"	

    public class CreateMerchantResponseDto 
    {
        public string Id { get; set;}
        public string Name { get; set;}
        public string Status { get; set; }
        public string Msg { get; set; }
        public MerchantBody Body { get; set; }

    }

    public class MerchantBody 
    {
        public string Mode { get; set; }
        public MerchantRaw Raw { get; set; } 
        
    }

    public class MerchantRaw
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Bvn { get; set; }
        public string BusinessName { get; set; }
        public string Nin { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public string Dob { get; set; }
        public string MerchantId { get; set; }
        
    }


   
}
