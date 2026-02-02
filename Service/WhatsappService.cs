using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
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
    public class WhatsappService : IWhatsappService
    {
        private readonly string BearerToken;
        private readonly string BaseUrl;
        private HttpClient _httpClient;

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };

        public WhatsappService(IRepositoryManager repositoryManager, IConfiguration configuration)
        {
            BearerToken = configuration.GetSection("CommsApi:bearerToken").Value;
            BaseUrl = configuration.GetSection("CommsApi:baseUrl").Value;
        }

        public async Task<bool> SendMessage(string businessId, SendWhatsappMessage message)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(businessId))
                parameters.Add("businessId", businessId);

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}api/{businessId}/WhatsApp/send");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", BearerToken);

                string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                HttpResponseMessage response = await _httpClient.PostAsJsonAsync($"{baseUrl}?{queryString}", message, default);
                var responseAsString = await response.Content.ReadAsStringAsync();


                if (response.StatusCode == HttpStatusCode.OK)
                    return true;

                return false;
            }
        }

        public async Task<bool> SendText(string businessId, SendWhatsappText message)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(businessId))
                parameters.Add("businessId", businessId);

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}api/{businessId}/WhatsApp/send-text");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", BearerToken);

                string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                HttpResponseMessage response = await _httpClient.PostAsJsonAsync($"{baseUrl}?{queryString}", message, default);
                var responseAsString = await response.Content.ReadAsStringAsync();


                if (response.StatusCode == HttpStatusCode.OK)
                    return true;

                return false;
            }
        }

        public async Task<bool> AddToCatalog(string businessId, List<AddToCatalogDto> items)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(businessId))
                parameters.Add("BusinessId", businessId);

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}api/{businessId}/WhatsApp/catalog-products");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", BearerToken);

                //var revs = JsonConvert.SerializeObject(item.RevenueCenterIds);


                HttpResponseMessage response = await _httpClient.PostAsJsonAsync($"{baseUrl}?{queryString}", items, default);
                var responseAsString = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.OK)
                    return true;

                return false;
            }
        }

        //"{\"errors\":{\"retailerId\":[\"Cannot deserialize the current JSON object (e.g. {\\\"name\\\":\\\"value\\\"}) into type 'System.Collections.Generic.List`1[FusionComms.DTOs.WhatsApp.WhatsAppProductDto]' because the type requires a JSON array (e.g. [1,2,3]) to deserialize correctly.\\nTo fix this error either change the JSON to a JSON array (e.g. [1,2,3]) or change the deserialized type so that it is a normal .NET type (e.g. not a primitive type like integer, not a collection type like an array or List<T>) that can be deserialized from a JSON object. JsonObjectAttribute can also be added to the type to force it to deserialize from a JSON object.\\nPath 'retailerId', line 1, position 14.\"]},\"type\":\"https://tools.ietf.org/html/rfc7231#section-6.5.1\",\"title\":\"One or more validation errors occurred.\",\"status\":400,\"traceId\":\"00-c4f2657d7b6593c17562c78b10601b86-29de8fad0b64c4c9-00\"}"

        public async Task<ServiceResponseModel<WhatsappResponseDto>> OnboardRestaurant(OnboardRestaurantDto item)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(item.BusinessId))
                parameters.Add("BusinessId", item.BusinessId);

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}api/{item.BusinessId}/WhatsApp/onboard-restaurant");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", BearerToken);

                HttpResponseMessage response = await _httpClient.PostAsJsonAsync($"{baseUrl}?{queryString}", item, default);
                var responseAsString = await response.Content.ReadAsStringAsync();


                if (string.IsNullOrEmpty(responseAsString))
                    return WhatsappResponseBreaker<WhatsappResponseDto>.BreakDown(response, new WhatsappResponse<WhatsappResponseDto>());
                    
                // Parse as JObject first to check structure
                var jsonObject = JObject.Parse(responseAsString);
                bool success = jsonObject["success"]?.ToObject<bool>() ?? false;
                string message = jsonObject["message"]?.ToString() ?? string.Empty;

                if (success == false)
                {
                    return new ServiceResponseModel<WhatsappResponseDto>
                    {
                        Status = ResponseStatus.Failed,
                        Message = message,
                        Data = null,
                        
                    };
                }

                // Has data property, deserialize normally
                var whatsappResponse = JsonConvert.DeserializeObject<WhatsappResponse<WhatsappResponseDto>>(responseAsString);
                
                return new ServiceResponseModel<WhatsappResponseDto>
                {
                    Status = ResponseStatus.Success,
                    //Data = whatsappResponse.Data,
                    Message = "Successfully Onboarded",
                    //Errors = whatsappResponse.Errors?.Select(e => e.Message).ToList() ?? new List<string>()
                };


                // var whatsappResponse = JsonConvert.DeserializeObject<WhatsappResponse<WhatsappResponseDto>>(responseAsString);


                // return WhatsappResponseBreaker<WhatsappResponseDto>.BreakDown(response, whatsappResponse);

                // var deserializedResponse = JsonSerializer.Deserialize<WhatsappResponse<WhatsappResponseDto>>(responseAsString, options);

                //     return WhatsappResponseBreaker<WhatsappResponseDto>.BreakDown(response, deserializedResponse);



                // if (response.StatusCode == HttpStatusCode.OK)
                //     return true;

                // return false;

                // if (string.IsNullOrEmpty(responseAsString))
                // return ResponseBreaker<WhatsappResponse>.BreakDown(response, new GlobalResponse<WhatsappResponse>());

                // var deserializedResponse = JsonSerializer.Deserialize<GlobalResponse<WhatsappResponse>>(responseAsString, options);

                // return ResponseBreaker<WhatsappResponse>.BreakDown(response, deserializedResponse);

            }
        }

        public async Task<bool> RemoveFromCatalog(string businessId, List<string> items)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(businessId))
                parameters.Add("BusinessId", businessId);

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}api/{businessId}/WhatsApp/catalog-products");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                _httpClient.DefaultRequestHeaders.Add("Authorization", BearerToken);
                string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));
                var request = new HttpRequestMessage(HttpMethod.Delete, $"{baseUrl}?{queryString}")
                {
                    Content = JsonContent.Create(items)
                };

                HttpResponseMessage response = await _httpClient.SendAsync(request, default);
                var responseAsString = await response.Content.ReadAsStringAsync();

                // HttpResponseMessage response = await _httpClient.DeleteAsync($"{baseUrl}?{queryString}&{queryParams}", default);

                if (response.StatusCode == HttpStatusCode.OK)
                    return true;

                return false;
            }
        }
        
        public async Task<ServiceResponseModel<WhatsappResponseDto>> EditCatalogItem(string businessId, string retailerId, AddToCatalogDto item)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(businessId))
                parameters.Add("BusinessId", businessId);

            if (!string.IsNullOrWhiteSpace(retailerId))
                parameters.Add("RetailerId", retailerId);

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}api/{businessId}/WhatsApp/catalog-products/{retailerId}");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", BearerToken);

                HttpResponseMessage response = await _httpClient.PutAsJsonAsync($"{baseUrl}?{queryString}", item, default);
                var responseAsString = await response.Content.ReadAsStringAsync();

                // Parse as JObject first to check structure
                var jsonObject = JObject.Parse(responseAsString);
                bool success = jsonObject["success"]?.ToObject<bool>() ?? false;
                string message = jsonObject["message"]?.ToString() ?? string.Empty;

                // If no data property, it's an error response
                if (jsonObject["data"] == null)
                {
                    return new ServiceResponseModel<WhatsappResponseDto>
                    {
                        Status = ResponseStatus.Failed,
                        Message = message,
                        Data = null,
                        //Errors = success ? new List<string>() : new List<string> { message }
                    };
                }

                // Has data property, deserialize normally
                var whatsappResponse = JsonConvert.DeserializeObject<WhatsappResponse<WhatsappResponseDto>>(responseAsString);
                
                return new ServiceResponseModel<WhatsappResponseDto>
                {
                    Status = ResponseStatus.Success,
                    Data = whatsappResponse.Data,
                    Message = whatsappResponse.Data.Message,
                };
            }
        }

        public async Task<ServiceResponseModel<WhatsappResponseDto>> AddFeaturedItems(string businessId, AddWhatsappFeatureItems item)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(businessId))
                parameters.Add("BusinessId", businessId);


            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}api/{businessId}/WhatsApp/featured-products");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", BearerToken);

                HttpResponseMessage response = await _httpClient.PutAsJsonAsync($"{baseUrl}?{queryString}", item, default);
                var responseAsString = await response.Content.ReadAsStringAsync();


                if (string.IsNullOrEmpty(responseAsString))
                    return WhatsappResponseBreaker<WhatsappResponseDto>.BreakDown(response, new WhatsappResponse<WhatsappResponseDto>());

                // Parse as JObject first to check structure
                var jsonObject = JObject.Parse(responseAsString);
                bool success = jsonObject["success"]?.ToObject<bool>() ?? false;
                string message = jsonObject["message"]?.ToString() ?? string.Empty;

                // If no data property, it's an error response
                if (success == false)
                {
                    return new ServiceResponseModel<WhatsappResponseDto>
                    {
                        Status = ResponseStatus.Failed,
                        Message = message,
                        Data = null,
                        //Errors = success ? new List<string>() : new List<string> { message }
                    };
                }

                // Has data property, deserialize normally
                var whatsappResponse = JsonConvert.DeserializeObject<WhatsappResponse<WhatsappResponseDto>>(responseAsString);

                return new ServiceResponseModel<WhatsappResponseDto>
                {
                    Status = ResponseStatus.Success,
                    Data = whatsappResponse.Data,
                    Message = whatsappResponse.Data.Message,
                    //Errors = whatsappResponse.Errors?.Select(e => e.Message).ToList() ?? new List<string>()
                };

            }
        }

        public async Task<ServiceResponseModel<List<FetchTemplateResponseDto>>> FetchTemplates(string businessId)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            // if (!string.IsNullOrWhiteSpace(businessId))
            //     parameters.Add("BusinessId", businessId);

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}api/{businessId}/WhatsApp/templates");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                //string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", BearerToken);

                HttpResponseMessage response = await _httpClient.GetAsync($"{baseUrl}", CancellationToken.None);
                var responseAsString = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(responseAsString))
                    return WhatsappResponseBreaker<List<FetchTemplateResponseDto>>.BreakDown(response, new WhatsappResponse<List<FetchTemplateResponseDto>>());

                // Parse as JObject first to check structure
                var jsonObject = JObject.Parse(responseAsString);
                var data = jsonObject["data"];
                bool success = jsonObject["success"]?.ToObject<bool>() ?? false;
                string message = jsonObject["message"]?.ToString() ?? string.Empty;

                if (success == false || data == null)
                {
                    return new ServiceResponseModel<List<FetchTemplateResponseDto>>
                    {
                        Status = ResponseStatus.Failed,
                        Message = "Failed to fetch templates",
                        Data = null,
                        
                    };
                }

                // Has data property, deserialize normally
                var whatsappResponse = JsonConvert.DeserializeObject<WhatsappResponse<List<FetchTemplateResponseDto>>>(responseAsString);

                return new ServiceResponseModel<List<FetchTemplateResponseDto>>
                {
                    Status = ResponseStatus.Success,
                    Data = whatsappResponse.Data,
                    Message = "Success",
                
                };

            }
        }

    }
    
}




