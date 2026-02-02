using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Entities.DatabaseModels;

namespace Entities.DatabaseModels
{
    public class BaseUser : IdentityUser
    {
     
        [NotMapped]
        public string HashedPassword { get; set; } 

        //[NotMapped]
        public string HashedPin { get; set; }
        [Column(TypeName = "bytea")]
        public byte[] EncryptPin { get; set; }
        [Column(TypeName = "bytea")]
        public byte[] Salt { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public DateTime DateModified { get; set; } = DateTime.UtcNow;

        public UserType UserType { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public string RoleName { get; set; }

        public string RefreshTokenKey { get; set; }
        public DateTime RefreshTokenExpirytime { get; set; }

        public string StaffId { get; set; }
        public Staff Staff { get; set; }

        public string AdminId { get; set; }
        public Admin Admin { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }
        public string IdNumber { get; set; }
    }

    public enum UserType
    {
        Staff,
        Admin,
        Customer
    }
}
