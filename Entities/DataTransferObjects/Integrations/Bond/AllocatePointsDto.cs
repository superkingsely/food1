using System.ComponentModel.DataAnnotations;
using Microsoft.Net.Http.Headers;

namespace Entities.DataTransferObjects.Integrations.Bond
{
    public class AllocatePointsDto
    {
        public string MerchantId { get; set; }
        public string CustomerId { get; set; }
        //public string Phone { get; set; }
        public decimal PurchaseValue { get; set; }
        
    }

    public class GetCustomersResponseDto 
    {
        public Content Content { get; set; }
        public bool IsSuccess { get; set; }
        public bool HasError { get; set; }
        public string ErrorMessage{ get; set; }
        public string Message { get; set; }
        
    }

    public class Content
    {
        public string Uid { get; set;}
        public string MerchantUid { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

    }

     public class SaveContent
    {
        public string MerchantCustomerUid { get; set;}
        public string MerchantUid { get; set; }
        public string CustomerUid{ get; set; }
        public string UserUid { get; set; }
        public int Points { get; set;}
        public string MerchantName { get; set; }
        public string MembershipId { get; set; }
        public string UserName { get; set; }
        public string Phone { get; set; }

    }

    // public class ErrorContent
    // {
    //     public bool HasError { get; set;}
    //     public string ErrorMessage { get; set; }
    //     public bool IsSuccess { get; set; }
    // }

    	// responseAsString	"{\"content\":null,\"error\":null,\"hasError\":true,\"errorMessage\":\"This customer is already registered with this merchant\",\"message\":\"\",\"requestId\":\"\",\"isSuccess\":false,\"requestTime\":\"2024-05-05T09:45:41.7415501Z\",\"responseTime\":\"2024-05-05T09:45:41.7728004Z\"}"	




   
}
