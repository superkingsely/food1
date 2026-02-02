using System;
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddNewsletterDto
    {
        public string RestaurantId {get; set;}
        public List<AddEmailDto> Emails { get; set; }

    }

    public class AddEmailDto
    {
        public string Email { get; set; }
    }

    public class GetEmailListDto
    {
        public string Email { get; set; }
    }

    public class GetNewsletterDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public List<GetEmailListDto> Emails { get; set; }
        public DateTime DateCreated {get; set;}
        public bool IsActive { get; set; }
    }

    public class UpdateNewsletterDto
    {
       public List<AddEmailDto> Emails { get; set; }
    }
    
}

