using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.FlutterWave;
using Entities.DataTransferObjects.Integrations.Nomba;
using Entities.DataTransferObjects.Integrations.PayStack;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class PaymentService : IPaymentService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IPayStackService _payStackService;
        private readonly INombaService _nombaService;
        private readonly IFlutterWaveService _flutterWaveService;
        private readonly IOrderEmailService _orderEmailService;
        private readonly IOrderService _orderService;
        private readonly INotificationService _notificationService;
        private readonly IOrderNotificationService _orderNotificationService;
        private readonly IWhatsappNotifService _whatsappNotifService;
        private readonly IWhatsappService _whatsappService;
        private readonly ICommsService _commsService;
        private readonly IMapper mapper;

        public PaymentService(IRepositoryManager repositoryManager, IPayStackService payStack,  INombaService nomba, IFlutterWaveService flutterWave, IMapper mapper, IOrderEmailService orderEmail, IOrderService order, INotificationService notificationService, IWhatsappService whatsappService, ICommsService commsService,IOrderNotificationService orderNotificationService, IWhatsappNotifService whatsappNotifService)
        {
            _repositoryManager = repositoryManager;
            _payStackService = payStack;
            _nombaService = nomba;
            _flutterWaveService = flutterWave;
            _orderEmailService = orderEmail;
            _orderService = order;
            _notificationService = notificationService;
            _whatsappService = whatsappService;
            _whatsappNotifService = whatsappNotifService;
            _orderNotificationService = orderNotificationService;
            _commsService = commsService;
            this.mapper = mapper;
        }

        public async Task<bool> TransactionWebhook(WebhookDto webhookModel, CancellationToken token)
        {
            if (webhookModel.Event != PaystackWebhookEvents.SUCCESS)
            {
                return false;
            }
            var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(webhookModel.Data.Metadata.TransactionId, false) ??
                        await _repositoryManager.OrderTransaction.GetOrderTransactionByRef(webhookModel.Data.Reference, false);

            //var webHookType = WebhookType.Transaction;

            if (trans.Status != ResponseStatus.Success)
            {
                return false;
            }

            var checkOrder = await _repositoryManager.Order.GetByTransaction(trans.Data.Id, true);
            var nombaAccount = await _repositoryManager.NombaRevenueCenter.GetNombaRevenueCenter(checkOrder.Data.RevenueCenterId, false);

            var verifyTransaction = await _payStackService.VerifyTransaction(nombaAccount.Data.NombaAccountId, webhookModel.Data.Reference, token);
            if (verifyTransaction is false)
            {
                return false;
            }

            if (webhookModel.Event != PaystackWebhookEvents.SUCCESS)
            {
                return false;
            }

            if (trans.Data.TransactionType == TransactionType.Credit.ToString())
            {

                var updateTrans = await  _orderService.CompleteTrans(trans.Data.Id, webhookModel.Data.Reference, true);
                if(updateTrans != true)
                {
                    return false;
                }

                var order = await _repositoryManager.Order.GetByTransaction(trans.Data.Id, true);
                if(order.Status == ResponseStatus.Success)
                {
                    await _orderService.WebOrderPayment(order.Data.Id);

                    await _orderEmailService.SendEmailWithTemplate(order.Data.Id, true);
                    //await _notificationService.SendOrderNotif(order.Data.RevenueCenterId, order.Data);

                    if (order.Data.Restaurant.KDSEnabled)
                    {

                        await _whatsappNotifService.SendNotification(new SendOrderNotifDto()
                        {
                            OrderId = order.Data.Id,
                            Slug = order.Data.Slug,
                            OrderStatus = order.Data.OrderStatus.ToString(),
                            CustomerName = order.Data.CustomerName,
                            TotalAmount = order.Data.TotalAmount.ToString(),
                            RevenueCenter = order.Data.RevenueCenter.Name,
                            RevenueCenterId = order.Data.RevenueCenterId,
                            RestaurantId = order.Data.RestaurantId,
                            Restaurant = order.Data.Restaurant.Name,
                            CreatedAt = DateTime.UtcNow,

                        });
                    }
                

                }

                //var order = await _repositoryManager.Order.GetOrder(trans.Data., false);

                return true;

            }

            return false;


        }

        public async Task<bool> NombaTransactionWebhook(NombaWebHookDto webhookModel, CancellationToken token)
        {
            var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(webhookModel.data.order.orderReference, true);
            //await _repositoryManager.OrderTransaction.GetOrderTransactionByRef(webhookModel.data.order.orderReference, false);

            if (trans.Status != ResponseStatus.Success)
            {
                return false;
            }

            //Get Restaurant accountId

            var nombaAccount = await _repositoryManager.NombaAccount.GetNombaAccountByRes(trans.Data.RestaurantId, true);

            var verifyTransaction = await _nombaService.VerifyNombaTransaction(nombaAccount.Data.AccountId, nombaAccount.Data.ClientId, nombaAccount.Data.ClientSecret, new NombaTransactionRequest ()
            {
                transactionRef = webhookModel.data.transaction.transactionId
            });

            if (verifyTransaction is false)
            {
                return false;
            }

            if (webhookModel.event_type != NombaWebhookEvents.SUCCESS)
            {
                return false;
            }

            if (trans.Data.TransactionType == TransactionType.Credit.ToString())
            {
                trans.Data.ReferenceNumber = webhookModel.data.order.orderReference;
                trans.Data.DateCompleted = DateTime.UtcNow;
                trans.Data.IsCompleted = true;
                var updateTrans = await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);
                if(updateTrans.Status != ResponseStatus.Success)
                {
                    return false;
                }

                var order = await _repositoryManager.Order.GetByTransaction(trans.Data.Id, true);
                if(order.Status == ResponseStatus.Success)
                {
                    await _orderService.WebOrderPayment(order.Data.Id);
                    
                    await _orderEmailService.SendEmailWithTemplate(order.Data.Id, true);


                }



                return true;

            }

            return false;


        }
        
        public async Task<string> WhatsappTransactionWebhook(NombaWebHookDto webhookModel, CancellationToken token)
        {
            var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(webhookModel.data.order.orderReference, true);
            //await _repositoryManager.OrderTransaction.GetOrderTransactionByRef(webhookModel.data.order.orderReference, false);

            if (trans.Status != ResponseStatus.Success)
            {
                return "Transaction Not Found";
            }

            //Get FI Restaurant accountId

            var nombaAccount = await _repositoryManager.NombaAccount.GetNombaAccountByRes("b540d3bc-9bb4-43ab-9c7b-5869c51a9d76", true);
            var resAccount = await _repositoryManager.Restaurant.GetRestaurant(trans.Data.RestaurantId, true);

            var verifyTransaction = await _nombaService.VerifyNombaTransaction(nombaAccount.Data.AccountId, nombaAccount.Data.ClientId, nombaAccount.Data.ClientSecret, new NombaTransactionRequest ()
            {
                transactionRef = webhookModel.data.transaction.transactionId
            });

            if (verifyTransaction is false)
            {
                return "Failed To Verify Transaction";
            }

            if (webhookModel.event_type != NombaWebhookEvents.SUCCESS)
            {
                return "Failed Event";
            }

            if (trans.Data.TransactionType == TransactionType.Credit.ToString())
            {
                trans.Data.ReferenceNumber = webhookModel.data.order.orderReference;
                trans.Data.DateCompleted = DateTime.UtcNow;
                trans.Data.IsCompleted = true;
                var updateTrans = await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);
                if(updateTrans.Status != ResponseStatus.Success)
                {
                    return "Failed To Update Transaction";
                }

                var order = await _repositoryManager.Order.GetByTransaction(trans.Data.Id, true);
                if (order.Status == ResponseStatus.Success)
                {
                    await _orderService.WhatsappOrderPayment(order.Data.Id);

                    await _orderEmailService.WhatsappEmailWithTemplate(order.Data.Id, true);

                    await _whatsappService.SendMessage(resAccount.Data.BusinessId, new SendWhatsappMessage()
                    {
                        PhoneNumber = order.Data.PhoneNumber,
                        TemplateName = "payment_confirmation_template",
                        BodyParameters = new List<string>()
                        {
                            $"{order.Data.CustomerName}", $"{order.Data.Slug}", $"{order.Data.TotalAmount:F2}", $"{order.Data.Restaurant.ContactNumber}"

                        }

                    });

                    // await _orderNotificationService.NotifyAllUsersOrderCreated(new
                    // {
                    //     order.Data.Slug,
                    //     order.Data.OrderStatus,
                    //     order.Data.CustomerName,
                    //     order.Data.TotalAmount,
                    //     CreatedAt = DateTime.UtcNow,
                    //     Message = $"New order {order.Data.Slug} created for {order.Data.CustomerName} in {order.Data.RevenueCenter}"
                    // });

                    await _whatsappNotifService.SendNotification(new SendOrderNotifDto()
                    {
                        OrderId = order.Data.Id,
                        Slug = order.Data.Slug,
                        OrderStatus = order.Data.OrderStatus.ToString(),
                        CustomerName = order.Data.CustomerName,
                        TotalAmount = order.Data.TotalAmount.ToString(),
                        RevenueCenter = order.Data.RevenueCenter.Name,
                        RevenueCenterId = order.Data.RevenueCenterId,
                        RestaurantId = order.Data.RestaurantId,
                        Restaurant = order.Data.Restaurant.Name,
                        CreatedAt = DateTime.UtcNow,

                    });



                }



                return "Transaction Successful";

            }

            return "Failed To Complete Transaction";


        }

        public async Task<string> EmbedlyWebhook(EmbedlyWebhookDto webhookModel, CancellationToken token)
        {
            var trans = await _repositoryManager.OrderTransaction.GetOrderTransactionByRef(webhookModel.Data.checkoutRef, false);

            if (trans.Status != ResponseStatus.Success)
            {
                return "Transaction Not Found";
            }

            //Get FI Restaurant accountId

            var nombaAccount = await _repositoryManager.NombaAccount.GetNombaAccountByRes("b540d3bc-9bb4-43ab-9c7b-5869c51a9d76", true);
            var resAccount = await _repositoryManager.Restaurant.GetRestaurant(trans.Data.RestaurantId, true);

            if (webhookModel.Event != EmbedlyWebhookEvents.SUCCESS)
            {
                return "Failed Event";
            }

            if (trans.Data.TransactionType == TransactionType.Credit.ToString())
            {
                // trans.Data.ReferenceNumber = webhookModel.data.order.orderReference;
                trans.Data.DateCompleted = DateTime.UtcNow;
                trans.Data.IsCompleted = true;
                var updateTrans = await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);
                if(updateTrans.Status != ResponseStatus.Success)
                {
                    return "Failed To Update Transaction";
                }

                var order = await _repositoryManager.Order.GetByTransaction(trans.Data.Id, true);
                if (order.Status == ResponseStatus.Success)
                {
                    await _orderService.WhatsappOrderPayment(order.Data.Id);

                    await _orderEmailService.WhatsappEmailWithTemplate(order.Data.Id, true);

                    await _whatsappService.SendMessage(resAccount.Data.BusinessId, new SendWhatsappMessage()
                    {
                        PhoneNumber = order.Data.PhoneNumber,
                        TemplateName = "payment_confirmation_template",
                        BodyParameters = new List<string>()
                        {
                            $"{order.Data.CustomerName}", $"{order.Data.Slug}", $"{order.Data.TotalAmount:F2}", $"{order.Data.Restaurant.ContactNumber}"

                        }

                    });

                    await _whatsappNotifService.SendNotification(new SendOrderNotifDto()
                    {
                        OrderId = order.Data.Id,
                        Slug = order.Data.Slug,
                        OrderStatus = order.Data.OrderStatus.ToString(),
                        CustomerName = order.Data.CustomerName,
                        TotalAmount = order.Data.TotalAmount.ToString(),
                        RevenueCenter = order.Data.RevenueCenter.Name,
                        RevenueCenterId = order.Data.RevenueCenterId,
                        RestaurantId = order.Data.RestaurantId,
                        Restaurant = order.Data.Restaurant.Name,
                        CreatedAt = DateTime.UtcNow,

                    });



                }



                return "Transaction Successful";

            }

            return "Failed To Complete Transaction";


        }


        public async Task<bool> FlwWebhook(FlwWebhookRequest request, CancellationToken token)
        {
            if (request is null)
            {
                return false;
            }

            if (await _flutterWaveService.VerifyFlwTransaction(request.Data.Tx_ref, token) is false)
            {
                return false;
            }

            var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(request.Data.Tx_ref, true) ??
            await _repositoryManager.OrderTransaction.GetOrderTransactionByRef(request.Data.Tx_ref, false); ;

            if (trans.Status != ResponseStatus.Success)
            {
                return false;
            }

            if (trans.Data.TransactionStatus == TransactionStatus.Completed)
            {
                return true;
            }

            if (trans.Data.TransactionType == TransactionType.Credit.ToString())
            {
                trans.Data.ReferenceNumber = request.Data.Tx_ref;
                trans.Data.DateCompleted = DateTime.UtcNow;
                trans.Data.IsCompleted = true;
                // var updateTrans = await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);
                // if(updateTrans.Status != ResponseStatus.Success)
                // {
                //     return false;
                // }

                var order = await _repositoryManager.Order.GetByTransaction(trans.Data.Id, true);
                if (order.Status == ResponseStatus.Success)
                {
                    await _orderService.WebOrderPayment(order.Data.Id);

                    var email = await _commsService.SendEmail(new SendEmailDto()
                    {
                        Message = $"Hello, \n\n" +
                                    $"Your Order {order.Data.Slug} Has Been Created Successfully\n" +
                                    $"Thank You",
                        Subject = "Order Notification",
                        ReciepeintAddress = order.Data.Email,
                        IsHtml = false
                    });

                }

                var updateTrans = await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);
                if (updateTrans.Status != ResponseStatus.Success)
                {
                    return false;
                }

                return true;


            }

            return false;

            //return await _flutterWaveService.VerifyFlwTransaction(request.Data.Tx_ref, token);

            //return await FinalizeTransaction(request.Data.Tx_ref, token);
        }

        public async Task<ServiceResponseModel<AssignResponse>> AssignDVA(string restaurantId, AssignDVA model, CancellationToken token)
        {
            var nomba = await _repositoryManager.NombaAccount.GetNombaAccountByRes(restaurantId, true);
            if (nomba.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<AssignResponse>
                {
                    Status = ResponseStatus.NotFound,
                    Message = "Payment Account Not Found"
                };
            }

            var response = await _payStackService.AssignDVA(nomba.Data.AccountId, model);
            if (response.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<AssignResponse>
                {
                    Status = ResponseStatus.Failed,
                    Message = "Failed To Assign Dedicated Virtual Account"
                };
            }

            return new ServiceResponseModel<AssignResponse>
            {
                Status = ResponseStatus.Success,
                Data = response.Data,
                Message = response.Data.Message
            };


        }

        public async Task<string> AssignWebhook(AssignWebhook webhookModel, CancellationToken token)
        {
            if (webhookModel.Event != AssignWebhookEvents.SUCCESS && webhookModel.Event != AssignWebhookEvents.PAYSUCCESS)
            {
                return "Event Failed";
            }

            if (webhookModel.Event == AssignWebhookEvents.SUCCESS)
            {
                var order = await _repositoryManager.Order.GetByEmail(webhookModel.Data.Customer.Email, true);
                if (order.Status != ResponseStatus.Success)
                {
                    return "Order Not Found";
                }

                var sendMessage = await _whatsappService.SendText(order.Data.Restaurant.BusinessId, new SendWhatsappText()
                {
                    PhoneNumber = webhookModel.Data.Customer.Phone,
                    TextContent = $"Dear {webhookModel.Data.Customer.First_name}, Please Make Your Payment Into this Account {webhookModel.Data.Dedicated_account.Account_number}, + /n + You will Receive a Confirmation Message Shortly After",
                });
            }

            else if (webhookModel.Event == AssignWebhookEvents.PAYSUCCESS)
            {
                var order = await _repositoryManager.Order.GetByEmail(webhookModel.Data.Customer.Email, true);

                var trans = await _repositoryManager.OrderTransaction.GetOrderTransactionByRef(order.Data.Transaction.ReferenceNumber, true);
                if (trans.Status != ResponseStatus.Success)
                {
                    return "Failed To Retrieve Transaction";
                }

                if (trans.Data.TransactionType == TransactionType.Credit.ToString())
                {

                    trans.Data.ReferenceNumber = webhookModel.Data.Reference;
                    trans.Data.DateCompleted = DateTime.UtcNow;
                    trans.Data.IsCompleted = true;

                    var updateTrans = await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);
                    if (updateTrans.Status != ResponseStatus.Success)
                    {
                        return "Failed To Update Transaction";
                    }
                }

                await _orderService.WhatsappOrderPayment(order.Data.Id);

                await _orderEmailService.WhatsappEmailWithTemplate(order.Data.Id, true);

                await _whatsappService.SendMessage(order.Data.Restaurant.BusinessId, new SendWhatsappMessage()
                {
                    PhoneNumber = order.Data.PhoneNumber,
                    TemplateName = "payment_confirmation_template",
                    BodyParameters = new List<string>()
                        {
                            $"{order.Data.CustomerName}", $"{order.Data.Slug}", $"{order.Data.TotalAmount:F2}", $"{order.Data.Restaurant.ContactNumber}"

                        }

                });

                await _whatsappNotifService.SendNotification(new SendOrderNotifDto()
                {
                    OrderId = order.Data.Id,
                    Slug = order.Data.Slug,
                    OrderStatus = order.Data.OrderStatus.ToString(),
                    CustomerName = order.Data.CustomerName,
                    TotalAmount = order.Data.TotalAmount.ToString(),
                    RevenueCenter = order.Data.RevenueCenter.Name,
                    RevenueCenterId = order.Data.RevenueCenterId,
                    RestaurantId = order.Data.RestaurantId,
                    Restaurant = order.Data.Restaurant.Name,
                    CreatedAt = DateTime.UtcNow,

                });

            }

            return "Success";


        }
        

        public async Task<string> WemaWebhook(WebhookDto webhookModel, CancellationToken token)
        {
            // if (webhookModel.Event != AssignWebhookEvents.SUCCESS && webhookModel.Event != AssignWebhookEvents.PAYSUCCESS)
            // {
            //     return "Event Failed";
            // }

            // if (webhookModel.Event == AssignWebhookEvents.SUCCESS)
            // {
            //     var order = await _repositoryManager.Order.GetByEmail(webhookModel.Data.Customer.Email, true);
            //     if (order.Status != ResponseStatus.Success)
            //     {
            //         return "Order Not Found";
            //     }

            //     var sendMessage = await _whatsappService.SendText(order.Data.Restaurant.BusinessId, new SendWhatsappText()
            //     {
            //         PhoneNumber = webhookModel.Data.Customer.Phone,
            //         TextContent = $"Dear {webhookModel.Data.Customer.First_name}, Please Make Your Payment Into this Account {webhookModel.Data.Dedicated_account.Account_number}, + /n + You will Receive a Confirmation Message Shortly After",
            //     });
            // }

            // else if (webhookModel.Event == AssignWebhookEvents.PAYSUCCESS)
            // {
            //     var order = await _repositoryManager.Order.GetByEmail(webhookModel.Data.Customer.Email, true);
                
            //     var trans = await _repositoryManager.OrderTransaction.GetOrderTransactionByRef(order.Data.Transaction.ReferenceNumber, true);
            //     if (trans.Status != ResponseStatus.Success)
            //     {
            //         return "Failed To Retrieve Transaction";
            //     }

            //     if (trans.Data.TransactionType == TransactionType.Credit.ToString())
            //     {

            //         trans.Data.ReferenceNumber = webhookModel.Data.Reference;
            //         trans.Data.DateCompleted = DateTime.UtcNow;
            //         trans.Data.IsCompleted = true;

            //         var updateTrans = await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);
            //         if (updateTrans.Status != ResponseStatus.Success)
            //         {
            //             return "Failed To Update Transaction";
            //         }
            //     }
                
            //     await _orderService.WhatsappOrderPayment(order.Data.Id);

            //     await _orderEmailService.WhatsappEmailWithTemplate(order.Data.Id, true);

            //     await _whatsappService.SendMessage(order.Data.Restaurant.BusinessId, new SendWhatsappMessage()
            //         {
            //             PhoneNumber = order.Data.PhoneNumber,
            //             TemplateName = "payment_confirmation_template",
            //             BodyParameters = new List<string>()
            //             {
            //                 $"{order.Data.CustomerName}", $"{order.Data.Slug}", $"{order.Data.TotalAmount:F2}", $"{order.Data.Restaurant.ContactNumber}"

            //             }

            //         });

            //         await _whatsappNotifService.SendNotification(new SendOrderNotifDto()
            //         {
            //             OrderId = order.Data.Id,
            //             Slug = order.Data.Slug,
            //             OrderStatus = order.Data.OrderStatus.ToString(),
            //             CustomerName = order.Data.CustomerName,
            //             TotalAmount = order.Data.TotalAmount.ToString(),
            //             RevenueCenter = order.Data.RevenueCenter.Name,
            //             RevenueCenterId = order.Data.RevenueCenterId,
            //             RestaurantId = order.Data.RestaurantId,
            //             Restaurant = order.Data.Restaurant.Name,
            //             CreatedAt = DateTime.UtcNow,

            //         });
            
            // }

            return "Success";


        }
    }
}
