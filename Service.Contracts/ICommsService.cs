using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface ICommsService
    {
        Task<bool> SendOTP(string recipient, CancellationToken token);
        Task<bool> VerifyOTP(string recipient, string OTP, CancellationToken token);
        Task<bool> SendEmail(SendEmailDto emailDto);
        Task<bool> SendEmailWithAttachment(SendEmailWithAttachmentsDto emailDto);
        Task<bool> SendEmailWithAttachmentV2(SendEmailWithAttachmentsDto emailDto);
    }
}
