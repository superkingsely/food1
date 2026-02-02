using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.Extensions.Configuration;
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
    public class WhatsappBusinessService : IWhatsappBusinessService
    {
        private readonly string Client_Id;
        private readonly string Client_Secret;
        private readonly string BaseUrl;
        private HttpClient _httpClient;

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };

        public WhatsappBusinessService(IRepositoryManager repositoryManager, IConfiguration configuration)
        {
            Client_Id = configuration.GetSection("Whatsapp:client_Id").Value;
            Client_Secret = configuration.GetSection("Whatsapp:client_secret").Value;
            BaseUrl = configuration.GetSection("Whatsapp:baseUrl").Value;
        }

        public async Task<bool> AddToWebhook(string business_token, string waba_Id, CancellationToken token)
        {

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}{waba_Id}/subscribed_apps");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", business_token);
                //_httpClient.DefaultRequestHeaders.Add("client_secret", Client_Secret);

                //string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                HttpResponseMessage response = await _httpClient.PostAsJsonAsync(baseUrl, token);
                var responseAsString = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.OK)
                    return true;

                return false;



            }

        }

        public async Task<bool> RegisterPhoneNumber(string business_token, string phoneNumberId, RegisterPhoneNumber register)
        {

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}{phoneNumberId}/register");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", business_token);
                //_httpClient.DefaultRequestHeaders.Add("client_secret", Client_Secret);

                //string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                HttpResponseMessage response = await _httpClient.PostAsJsonAsync(baseUrl, register);
                var responseAsString = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.OK)
                    return true;

                return false;



            }

        }


        public async Task<ServiceResponseModel<GetTokenResponseDto>> GetBusinessToken(string code, CancellationToken token)
        {

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}oauth/access_token");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                _httpClient.DefaultRequestHeaders.Add("client_id", Client_Id);
                _httpClient.DefaultRequestHeaders.Add("client_secret", Client_Secret);
                _httpClient.DefaultRequestHeaders.Add("code", code);

                //string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                HttpResponseMessage response = await _httpClient.GetAsync(baseUrl, token);
                var responseAsString = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<GetTokenResponseDto>.BreakDown(response, new GlobalResponse<GetTokenResponseDto>());

                var deserializedResponse = System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<GetTokenResponseDto>>(responseAsString, options);

                return ResponseBreaker<GetTokenResponseDto>.BreakDown(response, deserializedResponse);



            }

        }
    }
    
}




