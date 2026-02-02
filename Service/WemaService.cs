using AutoMapper;
using Entities.DataTransferObjects;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Service.Contracts;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using MongoDB.Driver.Core.WireProtocol.Messages;
using System.Net;
using Entities.DataTransferObjects.Integrations.Bond;
using Entities.DataTransferObjects.Integrations.Nomba;
using Entities.DataTransferObjects.Integrations.Wema;

namespace Service
{
    public class WemaService : IWemaService
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };

        private HttpClient httpClient;
        private readonly string baseUrl;
        private readonly string acctId;
        private readonly string grant;
        private readonly string aesSecretKey;

        public WemaService(IConfiguration configuration)
        {
            this.baseUrl = configuration.GetSection("Payments:Wema:baseUrl").Get<string>();
            this.acctId = configuration.GetSection("Payments:Wema:accountId").Get<string>();
            this.grant = configuration.GetSection("Payments:Wema:grant_type").Get<string>();
        }


        public async Task<ServiceResponseModel<InitializeWemaTransactionResponse>> InitializePayment(string key, InitializeWemaTransactionRequest model)
        {
                using (httpClient = new HttpClient())
                {
 
                    httpClient.BaseAddress = new Uri($"{baseUrl}bank-transfer/api/v1/bankTransfer/virtualAccount");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", $"{key}");

                    HttpResponseMessage response = await httpClient.PostAsJsonAsync($"{httpClient.BaseAddress}", model);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if (string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<InitializeWemaTransactionResponse>.BreakDown(response, new GlobalResponse<InitializeWemaTransactionResponse>());

                    var deserializedResponse = System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<InitializeWemaTransactionResponse>>(responseAsString, options);

                    return ResponseBreaker<InitializeWemaTransactionResponse>.BreakDown(response, deserializedResponse);

                }
        }

        public async Task<ServiceResponseModel<VerifyWemaTransactionResponse>> VerifyWemaTransaction(string key, string businessId, string merchantId, string transactionId)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(businessId))
                parameters.Add("businessId", businessId);

            if (!string.IsNullOrWhiteSpace(merchantId))
                parameters.Add("merchantId", merchantId);

            if (!string.IsNullOrWhiteSpace(transactionId))
                parameters.Add("transactionId", transactionId);
            
            using (httpClient = new HttpClient())
            {
                //httpClient.BaseAddress = new Uri($"{baseUrl}alatpaytransaction/api/v1/transactions/{settlementId}");
                httpClient.BaseAddress = new Uri($"{baseUrl}alatpaytransaction/api/v1/transactions/");

                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", $"{key}");

                string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                HttpResponseMessage response = await httpClient.GetAsync($"{httpClient.BaseAddress}?{queryString}");

                var responseAsString = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<VerifyWemaTransactionResponse>.BreakDown(response, new GlobalResponse<VerifyWemaTransactionResponse>());

                    var deserializedResponse = System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<VerifyWemaTransactionResponse>>(responseAsString, options);

                    return ResponseBreaker<VerifyWemaTransactionResponse>.BreakDown(response, deserializedResponse);
                
                
            }
        }


    }
}
