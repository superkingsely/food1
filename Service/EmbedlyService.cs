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
using Entities.DataTransferObjects.Integrations.Embedly;
using MongoDB.Driver.Core.WireProtocol.Messages;
using System.Net;
using Contracts;
using Entities.DataTransferObjects.Integrations.Wema;
//using Google.Apis.Http;

namespace Service
{
    public class EmbedlyService : IEmbedlyService
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };

        private readonly IRepositoryManager _repositoryManager;
        private readonly string apiKey;
        private readonly string baseUrl;
        private HttpClient httpClient;
        private IHttpClientFactory httpClientFactory;

        public EmbedlyService(IRepositoryManager repositoryManager, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _repositoryManager = repositoryManager;
            apiKey = configuration.GetSection("Payments:Embedly:apiKey").Value;
            baseUrl = configuration.GetSection("Payments:Embedly:baseUrl").Value;
            this.httpClientFactory = httpClientFactory;
        }

        public async Task<ServiceResponseModel<CheckoutData>> CheckoutWallet(CheckOutWalletDto model)
        {
                using (httpClient = new HttpClient())
                {                

                    Uri uri = new Uri($"{baseUrl}api/v1/checkout-wallet");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Add("x-api-key", $"{apiKey}");

                    HttpResponseMessage response = await httpClient.PostAsJsonAsync(uri, model);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if (response.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        return null;

                    }

                    if(string.IsNullOrEmpty(responseAsString)) 
                    return ResponseBreaker<CheckoutData>.BreakDown(response, new GlobalResponse<CheckoutData>());

                    var deserializedResponse = System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<CheckoutData>>(responseAsString, options);

                    return ResponseBreaker<CheckoutData>.BreakDown(response, deserializedResponse);
                    
                }
        }

        public async Task<ServiceResponseModel<InterBankTransferResponseDto>> InterBankTransfer(InterBankTransferRequestDto model)
        {
                using (var httpClient = httpClientFactory.CreateClient())
                {                
                    Uri uri = new Uri($"{baseUrl}api/Payout/inter-bank-transfer");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Add("x-api-key", $"{apiKey}");

                    HttpResponseMessage response = await httpClient.PostAsJsonAsync(uri, model);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if (response.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        return null;

                    }

                    if(string.IsNullOrEmpty(responseAsString)) 
                    return ResponseBreaker<InterBankTransferResponseDto>.BreakDown(response, new GlobalResponse<InterBankTransferResponseDto>());

                    var deserializedResponse = System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<InterBankTransferResponseDto>>(responseAsString, options);

                    return ResponseBreaker<InterBankTransferResponseDto>.BreakDown(response, deserializedResponse);
                    
                }
        }

        public async Task<ServiceResponseModel<List<GetBankAndCodeResponse>>> GetBankAndCode()
        {
                using (httpClient = new HttpClient())
                {          

                    Uri uri = new Uri($"{baseUrl}api/Payout/banks");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Add("x-api-key", $"{apiKey}");

                    HttpResponseMessage response = await httpClient.PostAsJsonAsync(uri, "");

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if (response.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        return null;

                    }

                    if(string.IsNullOrEmpty(responseAsString))
                    return ResponseBreaker<List<GetBankAndCodeResponse>>.BreakDown(response, new GlobalResponse<List<GetBankAndCodeResponse>>());

                    var deserializedResponse = System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<List<GetBankAndCodeResponse>>>(responseAsString, options);

                    return ResponseBreaker<List<GetBankAndCodeResponse>>.BreakDown(response, deserializedResponse);
                    
                }
        }



    }
}
