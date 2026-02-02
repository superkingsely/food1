using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DataTransferObjects
{
    public class ContactMessageDto
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string OrganizationName { get; set; }
        [Required]
        public string OrganizationEmail { get; set; }
        [Required]
        public string OrganizationPhoneNumber { get; set; }
        public string Country { get; set; }
        public string Note { get; set; }
    }

    public class ContactFormDto
    {
        public string FullName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        public string Subject { get; set; }
        [Required]
        public string Message { get; set; }
    }
}
