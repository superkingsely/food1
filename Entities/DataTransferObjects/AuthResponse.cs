using System;
namespace Entities.DataTransferObjects
{
    public class AuthResponse
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public string RoleName { get; set; }
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string SessionId {get; set;}
    }

        public class LoginWithPassword
        {
            public string IdNumber { get; set; }
            public string Password { get; set; }
        }

    public class CreateResponse
    {
        public string IdNumber { get; set; }
        public string UserName { get; set; }
        
    }

    public class CustomerResponse
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        
    }

    public class AdminResponse
    {
        public string AdminId { get; set; }

    }

}

