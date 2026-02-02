using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.DatabaseModels
{
    public class Admin : DbEntity
    {
        public string FirstName { get; set; }
        public string Email { get; set; }
        public string LastName { get; set; }
        public string UserId { get; set; }
        public BaseUser User { get; set; }
        public string IdNumber { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsAdmin { get; set; }
        public string UserName { get; set; } 
        public string RestaurantId { get; set;}

    }
}

