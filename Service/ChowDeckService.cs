using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.ChowDeck;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Service
{
    public class ChowdeckService : IChowdeckService
    {
        private readonly string AuthKey;
        private readonly string BaseUrl;
        private readonly int TransactionFee;
        private HttpClient _httpClient;

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };

        public ChowdeckService(IRepositoryManager repositoryManager, IConfiguration configuration)
        {
            AuthKey = configuration.GetSection("Deliveries:Chowdeck:authKey").Value;
            BaseUrl = configuration.GetSection("Deliveries:Chowdeck:baseUrl").Value;
            TransactionFee = int.Parse(configuration.GetSection("Deliveries:Chowdeck:baseUrl").Value);
        }

           public async Task<ServiceResponseModel<GetDeliveryFeeDto>> GetDeliveryFee(GetDeliveryFee item)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}relay/delivery/fee");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", AuthKey);

                HttpResponseMessage response = await _httpClient.PostAsJsonAsync($"{baseUrl}", item, default);
                var responseAsString = await response.Content.ReadAsStringAsync();


                if (string.IsNullOrEmpty(responseAsString))
                    return WhatsappResponseBreaker<GetDeliveryFeeDto>.BreakDown(response, new WhatsappResponse<GetDeliveryFeeDto>());
                    
                // Parse as JObject first to check structure
                var jsonObject = JObject.Parse(responseAsString);
                string success = jsonObject["status"]?.ToString() ?? "false";
                string message = jsonObject["message"]?.ToString() ?? string.Empty;

                if (success == "false")
                {
                    return new ServiceResponseModel<GetDeliveryFeeDto>
                    {
                        Status = ResponseStatus.Failed,
                        Message = message,
                        Data = null,
                        
                    };
                }

                // Deserialize the nested data object directly
                var dataObject = jsonObject["data"];
                var deliveryFeeData = dataObject?.ToObject<GetDeliveryFeeDto>();
                deliveryFeeData.total_amount += TransactionFee;
                deliveryFeeData.delivery_amount += TransactionFee;

                return new ServiceResponseModel<GetDeliveryFeeDto>
                {
                    Status = ResponseStatus.Success,
                    Data = deliveryFeeData,
                    Message = message,
                };
            }
        }


        public async Task<ServiceResponseModel<CreateDeliveryResponseDto>> CreateDelivery(CreateDeliveryDto item)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}relay/delivery");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", AuthKey);

                HttpResponseMessage response = await _httpClient.PostAsJsonAsync($"{baseUrl}", item, default);
                var responseAsString = await response.Content.ReadAsStringAsync();


                if (string.IsNullOrEmpty(responseAsString))
                    return WhatsappResponseBreaker<CreateDeliveryResponseDto>.BreakDown(response, new WhatsappResponse<CreateDeliveryResponseDto>());
                    
                // Parse as JObject first to check structure
                var jsonObject = JObject.Parse(responseAsString);
                string success = jsonObject["status"]?.ToString() ?? "false";
                string message = jsonObject["message"]?.ToString() ?? string.Empty;

                if (success == "false")
                {
                    return new ServiceResponseModel<CreateDeliveryResponseDto>
                    {
                        Status = ResponseStatus.Failed,
                        Message = message,
                        Data = null,
                        
                    };
                }

                // Deserialize the nested data object directly
                var dataObject = jsonObject["data"];
                var deliveryFeeData = dataObject?.ToObject<CreateDeliveryResponseDto>();

                return new ServiceResponseModel<CreateDeliveryResponseDto>
                {
                    Status = ResponseStatus.Success,
                    Data = deliveryFeeData,
                    Message = message,
                };
            }
        }

    }
    
}




