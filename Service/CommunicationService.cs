using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class CommunicationService : ICommunicationService
    {
        private readonly string SupportEmail;

        public CommunicationService(IConfiguration configuration)
        {
            SupportEmail = configuration.GetSection("SupportEmail").Value;
        }

        public async Task<ServiceResponseModel<SendEmailDto>> SendContactEmail(ContactFormDto model, CancellationToken token)
        {
            return new ServiceResponseModel<SendEmailDto>()
            {
                Data = new SendEmailDto()
                {
                    ReciepeintAddress = SupportEmail,
                    Subject = "New Contact Us Email",
                    Message = "You have recieved a new contact email from FoodEase website, please find the details below. \n\n" +
                         $"Subject: {model.Subject}\n" +
                         $"Name: {model.FullName}\n" +
                         $"Email: {model.Email}\n" +
                         $"Phone Number: {model.PhoneNumber}\n" +
                         $"Message: {model.Message}"
                },
                Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<SendEmailDto>> SendContactMessage(ContactMessageDto model, CancellationToken token)
        {
            return new ServiceResponseModel<SendEmailDto>()
            {
                Data = new SendEmailDto()
                {
                    ReciepeintAddress = SupportEmail,
                    Subject = "New Foodease Contact Request",
                    Message = "You have recieved a new contact email from FoodEase website, please find the details below. \n\n" +
                         $"Sender Name: {model.FullName}\n" +
                         $"Organization Name: {model.OrganizationName}\n" +
                         $"Organization Email: {model.OrganizationEmail}\n" +
                         $"Organization Phone Number: {model.OrganizationPhoneNumber}\n" +
                         $"Country: {model.Country}\n" +
                         $"Note: {model.Note}"
                },
                Status = ResponseStatus.Success
            };
        }
    }
}
