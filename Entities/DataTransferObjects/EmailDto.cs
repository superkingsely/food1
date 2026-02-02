using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace Entities.DataTransferObjects
{
    public class SendEmailDto
    {
        public string Subject { get; set; }
        public string Message { get; set; }
        public string ReciepeintAddress { get; set; }
        public bool IsHtml { get; set; }
        public List<BCC> Bcc { get; set; }
        //public List<EmailAttachment> Attachments { get; set;}
    }
    public class SendEmailWithAttachmentsDto
    {
        public string Message { get; set; }
        public string Subject { get; set; }
        public string ReciepeintAddress { get; set; }
        public bool IsHtml { get; set; }
        public List<EmailAttachment> Attachments { get; set; }
        public List<IFormFile> Files { get; set; }
    }

    public class EmailAttachment
    {
        public string FileName { get; set; }
        public byte[] Content { get; set; }
        public string ContentType { get; set; }
    }

    public class BCC
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public class SendOTP
    {
        public string ReciepeintAddress { get; set; }
    }

    public class SendWhatsappMessage
    {
        public string PhoneNumber { get; set; }
        public string TemplateName { get; set; }
        public List<string> BodyParameters { get; set; }
        //public string MediaId { get; set; }
    }

    public class SendWhatsappText
    {
        public string PhoneNumber { get; set; }
        public string TextContent { get; set; }
    
    }
}
