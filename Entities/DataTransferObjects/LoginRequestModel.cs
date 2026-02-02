using System;
namespace Entities.DataTransferObjects
{

    public class ClaimsToRoleModel
    {
        public List<string> Claims { get; set; }
        public string RoleName { get; set; }
    }
    
	public class LoginRequestModel
	{
        public string IdNumber { get; set; }
        public string HashedPin { get; set; }
    }

    public class AdminLoginRequest
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public class CustomerLoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}

