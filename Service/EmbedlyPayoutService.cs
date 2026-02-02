using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.Embedly;
using Entities.NonDbModels;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class EmbedlyPayoutService : IEmbedlyPayoutService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IRestaurantService _restaurantService;
        //private readonly string apiKey;
        //private readonly string baseUrl;
        private readonly string FI_ACCOUNTID;
        private readonly decimal FI_PERCENTAGE;
        private readonly string CURRENCY_ID;
        private readonly IEmbedlyService _embedlyService;
        private readonly IMapper mapper;

        public EmbedlyPayoutService(IRepositoryManager repositoryManager, IEmbedlyService embedlyService, IRestaurantService restaurantService, IConfiguration configuration, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
               FI_ACCOUNTID = configuration.GetSection("Payments:EmbedlyPayout:FI_ACCOUNTID").Value;
               FI_PERCENTAGE = decimal.Parse(configuration.GetSection("Payments:EmbedlyPayout:FI_PERCENTAGE").Value);
               CURRENCY_ID = configuration.GetSection("Payments:EmbedlyPayout:CURRENCY_ID").Value;
            _restaurantService = restaurantService;
            _embedlyService = embedlyService;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<List<GetBankAndCodeResponse>>> GetBankAndCode()
        {
            var embedlyPayout = await _embedlyService.GetBankAndCode();
            if (embedlyPayout.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<List<GetBankAndCodeResponse>>()
                {
                    Data = new List<GetBankAndCodeResponse>(),
                    Message = embedlyPayout.Message,
                    Status = ResponseStatus.Failed
                };
            }

            return new ServiceResponseModel<List<GetBankAndCodeResponse>>()
            {
                Data = embedlyPayout.Data,
                Message = "Embedly Payout Created Successfully",
                Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<InterBankTransferResponseDto>> CreateEmbedlyPayout(InterBankTransferRequestDto payoutDto, bool trackChanges)
        {
            var embedlyPayout = await _embedlyService.InterBankTransfer(payoutDto);
            if (embedlyPayout.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<InterBankTransferResponseDto>()
                {

                    Message = embedlyPayout.Message,
                    Status = ResponseStatus.Failed
                };
            }

            return new ServiceResponseModel<InterBankTransferResponseDto>()
            {
                Data = embedlyPayout.Data   ,
                Message = "Embedly Payout Created Successfully",
                Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<InterBankTransferResponseDto>> ClientPayoutV2( bool trackChanges)
        {
            var restaurantSetting = await _repositoryManager.Restaurant.GetPayoutRestaurants(true);
            
            if (restaurantSetting?.Data.Count() <= 0)
            {
                return new ServiceResponseModel<InterBankTransferResponseDto>
                {
                    Data = null,
                    Message = "No restaurants found for payout",
                    Status = ResponseStatus.Failed
                };
            }

            var fiRes = await _repositoryManager.RevenueCenter.GetRevenueCenter(FI_ACCOUNTID, true);
                        if (fiRes.Status != ResponseStatus.Success || fiRes.Data == null)
                        {
                             return new ServiceResponseModel<InterBankTransferResponseDto>
                            {
                                Data = null,
                                Message = "Failed to retrieve FI restaurant details",
                                Status = ResponseStatus.Failed
                            };
                        
                        }

            var payoutTasks = new List<Task>();
            var errors = new List<string>();

            foreach (var restaurant in restaurantSetting.Data)
            {
                try
                {
                    var revenueCenters = await _repositoryManager.RevenueCenter
                        .GetAllRevenueCentersByRestaurant(restaurant.Id, true, trackChanges);

                    if (revenueCenters?.Data == null) continue;

                    foreach (var revenueCenter in revenueCenters.Data)
                    {
                        var orders = await _repositoryManager.Order.PayoutOrders(restaurant.Id, revenueCenter.Id, true);

                        if (orders?.Data == null || !orders.Data.Any()) continue;

                        var totalSum = orders.Data.Sum(x => x.TotalAmount);
                        
                        if (totalSum <= 0) continue;

                        var transferAmount = restaurant.PayoutType == PayoutType.Percentage 
                            ? totalSum - (FI_PERCENTAGE * totalSum)
                            : totalSum - (orders.Data.Count * restaurant.TransactionFee);

                        // var fiAmount = restaurant.PayoutType == PayoutType.Percentage 
                        //     ? FI_PERCENTAGE * totalSum 
                        //     : orders.Data.Count * restaurant.TransactionFee;

                        var fiAmount = totalSum - transferAmount;

                        var transferRequest = new InterBankTransferRequestDto
                        {
                            amount = transferAmount,
                            currencyId = CURRENCY_ID,
                            destinationAccountName = revenueCenter.PayoutBankName,
                            destinationAccountNumber = revenueCenter.PayoutAccountNumber,
                            destinationBankCode = revenueCenter.PayoutBankCode,
                            remarks = $"Settlement for {restaurant.Name} on {DateTime.UtcNow:yyyy-MM-dd}",
                            sourceAccountName = revenueCenter.SourceAccountName,
                            sourceAccountNumber = revenueCenter.SourceAccountNumber
                        };

                        // Execute transfer asynchronously
                        payoutTasks.Add(ProcessTransferAsync(transferRequest, revenueCenter.Name, errors));

                        // Prepare and execute FI commission transfer
                        
                            var fiTransferRequest = CreateFICommissionTransfer(fiAmount, fiRes.Data, restaurant.Name);
                            var fiPayoutTask = ProcessTransferAsync(fiTransferRequest, $"{fiRes.Data.Name} (FI Commission)", errors);
                            payoutTasks.Add(fiPayoutTask);
                        

                    }
                }
                catch (Exception ex)
                {
                    errors.Add($"Error processing restaurant {restaurant.Name}: {ex.Message}");
                    // Log exception here
                }
            }

            // Wait for all transfers to complete
                await Task.WhenAll(payoutTasks);

            return new ServiceResponseModel<InterBankTransferResponseDto>
            {
                Data = null,
                Message = errors.Any() 
                    ? $"Payout completed with {errors.Count} error(s): {string.Join("; ", errors)}"
                    : "Payout successful",
                Status = !errors.Any() ? ResponseStatus.Success : ResponseStatus.Failed
            };
        }

        public async Task<ServiceResponseModel<InterBankTransferResponseDto>> ClientPayoutV3(bool trackChanges)
        {
            var restaurantSetting = await _repositoryManager.Restaurant.GetPayoutRestaurants(true);
            
            if (restaurantSetting?.Data.Count() <= 0)
            {
                return new ServiceResponseModel<InterBankTransferResponseDto>
                {
                    Data = null,
                    Message = "No restaurants found for payout",
                    Status = ResponseStatus.Failed
                };
            }

            var fiRes = await _repositoryManager.RevenueCenter.GetRevenueCenter(FI_ACCOUNTID, true);
                        if (fiRes.Status != ResponseStatus.Success || fiRes.Data == null)
                        {
                             return new ServiceResponseModel<InterBankTransferResponseDto>
                            {
                                Data = null,
                                Message = "Failed to retrieve FI restaurant details",
                                Status = ResponseStatus.Failed
                            };
                        
                        }

            var payoutTasks = new List<Task>();
            var errors = new List<string>();

            var revenueCenterTasks = restaurantSetting.Data
                .ToDictionary(
                    r => r.Id,
                    r => _repositoryManager.RevenueCenter.GetAllRevenueCentersByRestaurant(r.Id, true, trackChanges)
                );

            await Task.WhenAll(revenueCenterTasks.Values);

            // var orderTasks = new Dictionary<(string RestaurantId, string RevenueCenterId), Task<ServiceResponseModel<List<Order>>>>();

            // foreach (var restaurant in restaurantSetting.Data)
            // {
            //     var revenueCenters = await revenueCenterTasks[restaurant.Id];
            //     if (revenueCenters?.Data == null) continue;

            //     foreach (var revenueCenter in revenueCenters.Data)
            //     {
            //         orderTasks[(restaurant.Id, revenueCenter.Id)] = 
            //             _repositoryManager.Order.PayoutOrders(restaurant.Id, revenueCenter.Id, true);
            //     }
            // }

            // await Task.WhenAll(orderTasks.Values);

            foreach (var restaurant in restaurantSetting.Data)
            {
                try
                {
                    var revenueCenters = await revenueCenterTasks[restaurant.Id];
                    
                    if (revenueCenters?.Data == null) continue;

                    foreach (var revenueCenter in revenueCenters.Data)
                    {
                        var orders = await _repositoryManager.Order.PayoutOrders(restaurant.Id, revenueCenter.Id, true);

                        if (orders?.Data.Count() <= 0) continue;

                        var totalSum = orders.Data.Sum(x => x.TotalAmount);
                        
                        if (totalSum <= 0) continue;

                        var transferAmount = restaurant.PayoutType == PayoutType.Percentage 
                            ? totalSum - (FI_PERCENTAGE * totalSum)
                            : totalSum - (orders.Data.Count * restaurant.TransactionFee);

                        var fiAmount = totalSum - transferAmount;

                        var transferRequest = new InterBankTransferRequestDto
                        {
                            amount = transferAmount,
                            currencyId = CURRENCY_ID,
                            destinationAccountName = revenueCenter.PayoutBankName,
                            destinationAccountNumber = revenueCenter.PayoutAccountNumber,
                            destinationBankCode = revenueCenter.PayoutBankCode,
                            remarks = $"Settlement for {restaurant.Name} on {DateTime.UtcNow:yyyy-MM-dd}",
                            sourceAccountName = revenueCenter.SourceAccountName,
                            sourceAccountNumber = revenueCenter.SourceAccountNumber
                        };

                        //var testPay = await _embedlyService.InterBankTransfer(transferRequest);

                        payoutTasks.Add(ProcessTransferAsync(transferRequest, revenueCenter.Name, errors));

                        var fiTransferRequest = CreateFICommissionTransfer(fiAmount, revenueCenter, fiRes.Data.Name);
                        var fiPayoutTask = ProcessTransferAsync(fiTransferRequest, $"{restaurant.Name} (FI Commission)", errors);
                        payoutTasks.Add(fiPayoutTask);
                    }
                }
                catch (Exception ex)
                {
                    errors.Add($"Error processing restaurant {restaurant.Name}: {ex.Message}");
                }
            }

            // Wait for all transfers to complete
                await Task.WhenAll(payoutTasks);

            return new ServiceResponseModel<InterBankTransferResponseDto>
            {
                Data = null,
                Message = errors.Any() 
                    ? $"Payout completed with {errors.Count} error(s): {string.Join("; ", errors)}"
                    : "Payout successful",
                Status = !errors.Any() ? ResponseStatus.Success : ResponseStatus.Failed
            };
        }

        private async Task ProcessTransferAsync(InterBankTransferRequestDto request, string identifier, List<string> errors)
        {
            try
            {
                var result = await _embedlyService.InterBankTransfer(request);
                
                if (result == null || !result.Status.Equals(ResponseStatus.Success))
                {
                    errors.Add($"Transfer failed for {identifier}");
                }
            }
            catch (Exception ex)
            {
                errors.Add($"Transfer exception for {identifier}: {ex.Message}");
            }
        }

        private InterBankTransferRequestDto CreateFICommissionTransfer(decimal amount, dynamic revenueCenter, string restaurantName)
        {
            return new InterBankTransferRequestDto
            {
                amount = amount,
                currencyId = "45852f0c-84fa-410c-b66c-1ffec56e5cd8",
                destinationAccountName = "FUSION INTELLIGENCE TECHNOLOGIES",
                destinationAccountNumber = revenueCenter.PayoutAccountNumber, 
                destinationBankCode = revenueCenter.PayoutBankCode, 
                remarks = $"Settlement for FI from {restaurantName} on {DateTime.UtcNow:yyyy-MM-dd}",
                sourceAccountName = revenueCenter.SourceAccountName,
                sourceAccountNumber = revenueCenter.SourceAccountNumber
            };
        }

        public async Task InitilizePayOutCron(int minute = 0)
        {
            await Task.Run(() => RecurringJob.AddOrUpdate<IEmbedlyPayoutService>("ClientPayOut", c => c.ClientPayoutV2( true), $"0 2 * * *"));
        }
      
    }

}