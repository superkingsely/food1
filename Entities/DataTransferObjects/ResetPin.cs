using System;
namespace Entities.DataTransferObjects
{
	public class ResetPin
	{
        public string OldPin {get; set;}
        public string HashedPin { get; set; }
    }

    public class ChangePin
	{
        //public string OldPin {get; set;}
        public string HashedPin { get; set; }
    }

    public class ChangePassword
    {
        //public string UserName { get; set; }
        public string OldPassword {get; set;}
        public string Password { get; set; }
    }
    public class ResetPassword
    {
        //public string UserName { get; set; }
        //public string OldPassword {get; set;}
        public string Password { get; set; }
    }
}

