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
using DocumentFormat.OpenXml.Office2016.Drawing.Charts;

namespace Service
{
    public class OrderEmailService : IOrderEmailService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IRazorViewService razorViewService;
        private readonly ICommsService commsService;
        private readonly IMapper mapper;

        public OrderEmailService(IRepositoryManager repositoryManager, IMapper mapper, IRazorViewService razorView, ICommsService comms)
        {
            _repositoryManager = repositoryManager;
            razorViewService = razorView;
            commsService = comms;
            this.mapper = mapper;


        }

        public async Task SendEmailWithTemplate(string orderId, bool trackChanges)
        {
            var order = await _repositoryManager.Order.GetOrder(orderId, trackChanges);

            if (order.Status == ResponseStatus.Success)
            {
                var restaurantSetting = await _repositoryManager.RestaurantSetting.GetByRestaurant(order.Data.RestaurantId, trackChanges);
                decimal taxes = 0;
                decimal taxSum = 0;

                if (order.Data.Restaurant.TaxExclusive == false)
                {

                    var toAdd = await _repositoryManager.Tax.GetAllTax(order.Data.RestaurantId, trackChanges);

                    foreach (var tax in toAdd.Data.Where(c => c.IsActive == true))
                    {
                        taxSum += tax.Amount;
                    }


                    // How Much the restaurant Pays in Taxes (Tax Inclusive Calculation)
                    taxes += taxSum / (taxSum + 100) * order.Data.TotalAmount;


                }
                else
                {
                    foreach (var tax in order.Data.Taxes)
                    {
                        taxSum += tax.Amount;
                    }

                    taxes = order.Data.TotalAmount * (taxSum / 100);

                }

                decimal rounded = Math.Round(taxes, 2);


                //string barCode = order.Data.Id;
                var itemList = mapper.Map<List<OrderItemViewModel>>(order.Data.Items);
                var orderVM = new OrderEmailViewModel()
                {
                    Id = order.Data.Id,
                    Email = order.Data.Email,
                    Name = order.Data.CustomerName,
                    OrderSlug = order.Data.Slug,
                    TotalAmount = order.Data.TotalAmount,
                    RestaurantAddress = order.Data.RevenueCenter.Address,
                    RestaurantName = order.Data.Restaurant.Name,
                    DateOrdered = order.Data.DateCreated,
                    PhoneNumber = order.Data.PhoneNumber,
                    RestaurantEmail = order.Data.Restaurant.Email,
                    RestaurantPhoneNumber = order.Data.RevenueCenter.PhoneNumber,
                    Items = itemList,
                    Discount = order.Data.DiscountAmount,
                    Taxes = rounded


                };

                var bcc = new List<BCC>();

                bcc.Add(new BCC()
                {
                    Name = "Call Center",
                    Email = "callcenter@alliedfcs.com"

                });


                //var attachmentFile = QRGenerator.ConvertBitmapToIFormFile(QRGenerator.Generate(barCode), $"{order.Id}.png");
                var htmlView = await razorViewService.GetHTMLFromView("order-email.cshtml", orderVM);

                await commsService.SendEmail(new SendEmailDto()
                {
                    ReciepeintAddress = order.Data.Email,
                    Subject = "Online Order Confirmation Email",
                    Message = htmlView,
                    IsHtml = true,
                    Bcc = bcc
                    //Files = new List<IFormFile>() { attachmentFile }
                });
                //File.Delete($"{order.Data.Id}.png");



            }
        }

        public async Task WhatsappEmailWithTemplate(string orderId, bool trackChanges)
        {
            var order = await _repositoryManager.Order.GetOrder(orderId, trackChanges);

            if (order.Status == ResponseStatus.Success)
            {
                var restaurantSetting = await _repositoryManager.RestaurantSetting.GetByRestaurant(order.Data.RestaurantId, trackChanges);
                decimal taxes = 0;
                decimal taxSum = 0;

                if (order.Data.Restaurant.TaxExclusive == false)
                {

                    var toAdd = await _repositoryManager.Tax.GetAllTax(order.Data.RestaurantId, trackChanges);

                    foreach (var tax in toAdd.Data.Where(c => c.IsActive == true))
                    {
                        taxSum += tax.Amount;
                    }


                    // How Much the restaurant Pays in Taxes (Tax Inclusive Calculation)
                    taxes += taxSum / (taxSum + 100) * order.Data.TotalAmount;


                }
                else
                {
                    foreach (var tax in order.Data.Taxes)
                    {
                        taxSum += tax.Amount;
                    }

                    taxes = order.Data.TotalAmount * (taxSum / 100);

                }

                decimal rounded = Math.Round(taxes, 2);


                //string barCode = order.Data.Id;
                var itemList = mapper.Map<List<OrderItemViewModel>>(order.Data.Items);
                var orderVM = new WhatsappEmailViewModel()
                {
                    Id = order.Data.Id,
                    Email = order.Data.Email,
                    Name = order.Data.CustomerName,
                    OrderSlug = order.Data.Slug,
                    TotalAmount = order.Data.TotalAmount,
                    RevenueCenter = order.Data.RevenueCenter.Name,
                    RevenueCenterAddress = order.Data.RevenueCenter.Address,
                    RestaurantName = order.Data.Restaurant.Name,
                    DateOrdered = order.Data.DateCreated,
                    PhoneNumber = order.Data.PhoneNumber,
                    DeliveryAddress = order.Data.Address,
                    Items = itemList,
                    Discount = order.Data.DiscountAmount,
                    Taxes = rounded,
                    Notes = order.Data.Adjustments,

                };

                var bcc = new List<BCC>();

                bcc.Add(new BCC()
                {
                    Name = "Confirmation Email",
                    Email = "malik@food-ease.io"

                });


                //var attachmentFile = QRGenerator.ConvertBitmapToIFormFile(QRGenerator.Generate(barCode), $"{order.Id}.png");
                var htmlView = await razorViewService.GetHTMLFromView("whatsapp-email.cshtml", orderVM);

                await commsService.SendEmail(new SendEmailDto()
                {
                    ReciepeintAddress = order.Data.Email,
                    Subject = "Online Order Confirmation Email",
                    Message = $"Your Order {order.Data.Slug} has been Confirmed. Thank You For Your Purchase",
                    IsHtml = true,
                    //Bcc = bcc
                    //Files = new List<IFormFile>() { attachmentFile }
                });
                //File.Delete($"{order.Data.Id}.png");

                var send = await commsService.SendEmail(new SendEmailDto()
                {
                    ReciepeintAddress = order.Data.Restaurant.Email,
                    Subject = "Whatsapp Order Purchase",
                    Message = htmlView,
                    IsHtml = true,
                    Bcc = bcc
                });

            }
        }

        public async Task<ServiceResponseModel<bool>> TestEmail(string orderId, bool trackChanges)
        {
            var order = await _repositoryManager.Order.GetOrder(orderId, trackChanges);

            if (order.Status == ResponseStatus.Success)
            {
                var restaurantSetting = await _repositoryManager.RestaurantSetting.GetByRestaurant(order.Data.RestaurantId, trackChanges);
                decimal taxes = 0;
                decimal taxSum = 0;

                if (order.Data.Restaurant.TaxExclusive == false)
                {

                    var toAdd = await _repositoryManager.Tax.GetAllTax(order.Data.RestaurantId, trackChanges);

                    foreach (var tax in toAdd.Data.Where(c => c.IsActive == true))
                    {
                        taxSum += tax.Amount;
                    }


                    // How Much the restaurant Pays in Taxes (Tax Inclusive Calculation)
                    taxes += taxSum / (taxSum + 100) * order.Data.TotalAmount;


                }
                else
                {
                    foreach (var tax in order.Data.Taxes)
                    {
                        taxSum += tax.Amount;
                    }

                    taxes = order.Data.TotalAmount * (taxSum / 100);

                }

                decimal rounded = Math.Round(taxes, 2);


                //string barCode = order.Data.Id;
                var itemList = mapper.Map<List<OrderItemViewModel>>(order.Data.Items);
                var orderVM = new WhatsappEmailViewModel()
                {
                    Id = order.Data.Id,
                    Email = order.Data.Email,
                    Name = order.Data.CustomerName,
                    OrderSlug = order.Data.Slug,
                    TotalAmount = order.Data.TotalAmount,
                    RevenueCenter = order.Data.RevenueCenter.Name,
                    RevenueCenterAddress = order.Data.RevenueCenter.Address,
                    RestaurantName = order.Data.Restaurant.Name,
                    DateOrdered = order.Data.DateCreated,
                    PhoneNumber = order.Data.PhoneNumber,
                    DeliveryAddress = order.Data.Address,
                    Items = itemList,
                    Discount = order.Data.DiscountAmount,
                    Taxes = rounded,
                    Notes = order.Data.Adjustments,
                    ServiceType = order.Data.ServiceType

                };

                var bcc = new List<BCC>();

                bcc.Add(new BCC()
                {
                    Name = "Confirmation Email",
                    Email = "malik@food-ease.io"

                });


                //var attachmentFile = QRGenerator.ConvertBitmapToIFormFile(QRGenerator.Generate(barCode), $"{order.Id}.png");
                var htmlView = await razorViewService.GetHTMLFromView("whatsapp-email.cshtml", orderVM);

                await commsService.SendEmail(new SendEmailDto()
                {
                    ReciepeintAddress = order.Data.Email,
                    Subject = "Online Order Confirmation Email",
                    Message = $"Your Order {order.Data.Slug} has been Confirmed. Thank You For Your Purchase",
                    IsHtml = true,
                    //Bcc = bcc
                    //Files = new List<IFormFile>() { attachmentFile }
                });
                //File.Delete($"{order.Data.Id}.png");

                var send = await commsService.SendEmail(new SendEmailDto()
                {
                    ReciepeintAddress = "malik@food-ease.io",
                    Subject = "Whatsapp Order Purchase",
                    Message = htmlView,
                    IsHtml = true,
                    Bcc = bcc
                });

            }

            return new ServiceResponseModel<bool>()
            {
                Data = true,
                Message = "Test Email Sent",
                Status = ResponseStatus.Success
            };

            
        } 

        // public async Task<ServiceResponseModel<string>> SendOrderNotif(string revenueCenterId, string token)
        // {

        //     var rev = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
        //     if (rev.Status != ResponseStatus.Success)
        //     {
        //         return new ServiceResponseModel<string>()
        //         {
        //             Message = "Rev Center does not exist",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }


        //     return new ServiceResponseModel<string>()
        //     {
        //         //Data = mapper.Map<string>(updateResult.Data),
        //         Message = "An Order Has Been Placed On Web",
        //         Status = ResponseStatus.Success
        //     };
        // }   


        // public async Task<ServiceResponseModel<string>> SendOrderNotif(string revenueCenterId, string orderDetails)
        // {

        //     var rev = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
        //     if (rev.Status != ResponseStatus.Success)
        //     {
        //         return new ServiceResponseModel<string>()
        //         {
        //             Message = "Revenue Center does not exist",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

        //     if (rev.Data.DeviceTokens.Count <= 0)
        //     {
        //         return new ServiceResponseModel<string>()
        //         {
        //             Message = "No device tokens found for this Revenue Center",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

        //     var deviceTokens = rev.Data.DeviceTokens;

        //     var firebaseConfig = configuration.GetSection("Firebase").Get<FirebaseConfig>();

        //     var credentials = GoogleCredential.FromJson(JsonSerializer.Serialize(new
        // {
        //     type = "service_account",
        //     project_id = firebaseConfig.ProjectId,
        //     private_key = firebaseConfig.PrivateKey.Replace("\\n", "\n"),
        //     client_email = firebaseConfig.ClientEmail
        // }));

        // FirebaseApp.Create(new AppOptions()
        // {
        //     Credential = credentials,
        //     ProjectId = firebaseConfig.ProjectId
        // });

        //     // Create the notification message
        //     var message = new MulticastMessage()
        //     {
        //         Tokens = (IReadOnlyList<string>)deviceTokens,
        //         Notification = new Notification()
        //         {
        //             Title = "New Order Placed",
        //             Body = $"A new order has been placed on web. {orderDetails}"
        //         },
        //         Data = new Dictionary<string, string>()
        //         {
        //             { "revenueCenterId", revenueCenterId },
        //             { "orderDetails", orderDetails }
        //         }
        //     };

        //     try
        //     {
        //         // Send the message
        //         var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);

        //         return new ServiceResponseModel<string>()
        //         {
        //             Data = $"Successfully sent messages: {response.SuccessCount}/{deviceTokens.Count}",
        //             Message = "Notifications sent successfully",
        //             Status = ResponseStatus.Success
        //         };
        //     }
        //     catch (Exception ex)
        //     {
        //         return new ServiceResponseModel<string>()
        //         {
        //             Message = $"Error sending notifications: {ex.Message}",
        //             Status = ResponseStatus.Failed
        //         };
        //     }
        // }


    }
}
