using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
	public class GenerateRefreshTokenDto
	{
		
            [Required]
            public string CurrentJWT { get; set; }

            [Required]
            public string RefreshToken { get; set; }
        
	}

    public class RequestBearerTokenModel
    {
        public string UserId { get; set; }
    }
}

