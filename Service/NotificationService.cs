using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace Service
{
    public class NotificationService : INotificationService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly string projectId;
        private readonly string privateKey;
        private readonly string clientEmail;

        public NotificationService(IRepositoryManager repositoryManager,IConfiguration configuration)
        {
            _repositoryManager = repositoryManager;
            projectId = configuration.GetSection("Notifications:FireBase:projectId").Value;
            privateKey = configuration.GetSection("Notifications:FireBase:private_key").Value;
            clientEmail = configuration.GetSection("Notifications:FireBase:client_email").Value;
        }


        public async Task<ServiceResponseModel<string>> SendOrderNotif(string revenueCenterId, Order order)
        {
          
            var rev = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
            if (rev.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<string>()
                {
                    Message = "Revenue Center does not exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            if (rev.Data.DeviceTokens.Count <= 0)
            {
                return new ServiceResponseModel<string>()
                {
                    Message = "No device tokens found for this Revenue Center",
                    Status = ResponseStatus.NotFound
                };
            }

            // exact token strings from the rev center
            var tokenStrings = rev.Data.DeviceTokens.Select(c => c.Token).ToList();

            if (FirebaseApp.DefaultInstance == null)
            {
                var credentials = GoogleCredential.FromJson(JsonSerializer.Serialize(new
                {
                    type = "service_account",
                    project_id = projectId,
                    private_key = privateKey.Replace("\\n", "\n"),
                    client_email = clientEmail
                }));

                FirebaseApp.Create(new AppOptions()
                {
                    Credential = credentials,
                    ProjectId = projectId
                });
            }

            // Create the notification message
            var message = new MulticastMessage()
            {
                Tokens = tokenStrings,
                // Notification = new Notification()
                // {
                //     Title = "New Order Placed",
                //     Body = $"A new order has been placed on web. {orderDetails}"
                // },
                Data = new Dictionary<string, string>()
                {
                    { "body", "Order Amount is" + ' ' + order.TotalAmount.ToString() },
                    { "title", "Order Slug is" + ' ' + order.Slug }
                }
            };

            try
            {
                // Send the message
                var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);

                return new ServiceResponseModel<string>()
                {
                    Data = $"Successfully sent messages: {response.SuccessCount}/{tokenStrings.Count}",
                    Message = "Notifications sent successfully",
                    Status = ResponseStatus.Success
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponseModel<string>()
                {
                    Message = $"Error sending notifications: {ex.Message}",
                    Status = ResponseStatus.Failed
                };
            }
        }


    }
}
