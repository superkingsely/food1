using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface ICommunicationService
    {
        Task<ServiceResponseModel<SendEmailDto>> SendContactMessage(ContactMessageDto model, CancellationToken token);
        Task<ServiceResponseModel<SendEmailDto>> SendContactEmail(ContactFormDto model, CancellationToken token);
    }
}
