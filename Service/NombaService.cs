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
using Entities.DataTransferObjects.Integrations.Nomba;
using MongoDB.Driver.Core.WireProtocol.Messages;
using System.Net;
using Entities.DataTransferObjects.Integrations.Bond;

namespace Service
{
    public class NombaService : INombaService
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
        //private readonly string clientId;
        //private readonly string client;
        //private readonly INombaAccountService nombaAccountService;
        private readonly string aesSecretKey;

        public NombaService(IConfiguration configuration)
        {
            this.baseUrl = configuration.GetSection("Payments:Nomba:baseUrl").Get<string>();
            this.acctId = configuration.GetSection("Payments:Nomba:accountId").Get<string>();
            this.grant = configuration.GetSection("Payments:Nomba:grant_type").Get<string>();
            //this.clientId = configuration.GetSection("Payments:Nomba:client_id").Get<string>();
            //this.client = configuration.GetSection("Payments:Nomba:client_secret").Get<string>();
            //this.nombaAccountService = nombaAccountService;
            this.aesSecretKey = configuration.GetSection("Encryption:SecretKey").Value;
        }


        public async Task<ServiceResponseModel<InitializeNombaTransactionResponse>> InitializePayment(string accountId, string clientId, string token, InitializeNombaTransactionRequest model)
        {
            var auth = token;
            var authToken = await GetNombaToken(accountId, clientId, token);
            if (authToken.Data != null)
            {
                auth = authToken.Data.access_token;
            }
                using (httpClient = new HttpClient())
                {
 
                    httpClient.BaseAddress = new Uri($"{baseUrl}checkout/order");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {auth}");
                    httpClient.DefaultRequestHeaders.Add("accountId", $"{accountId}");

                    HttpResponseMessage response = await httpClient.PostAsJsonAsync($"{httpClient.BaseAddress}", model);

                    var responseAsString = await response.Content.ReadAsStringAsync();
                    

                    // if (response.StatusCode != System.Net.HttpStatusCode.OK)
                    // {
                    //     return null;

                    // }

                    if (string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<InitializeNombaTransactionResponse>.BreakDown(response, new GlobalResponse<InitializeNombaTransactionResponse>());

                    var deserializedResponse = System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<InitializeNombaTransactionResponse>>(responseAsString, options);

                    return ResponseBreaker<InitializeNombaTransactionResponse>.BreakDown(response, deserializedResponse);

                    // var result = JsonConvert.DeserializeObject<PaymentResponse>(responseAsString);

                    // return result;
                }
        }

        public async Task<ServiceResponseModel<NombaToken>> GetNombaToken(string accountId, string clientId, string secret)
        {
            
            using (httpClient = new HttpClient())
            {
                Uri uri = new Uri($"{baseUrl}auth/token/issue");


                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("accountId", $"{accountId}");


                HttpResponseMessage responseMessage = await httpClient.PostAsJsonAsync(uri, new InitialNombaTokenRequest()
                {
                    grant_type = $"{grant}",
                    client_id = $"{clientId}",
                    client_secret = $"{secret}"
                });

                string responseContent = await responseMessage.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(responseContent)) return ResponseBreaker<NombaToken>.BreakDown(responseMessage, new GlobalResponse<NombaToken>());

                var deserializedResponse =  System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<NombaToken>>(responseContent, options);

                return ResponseBreaker<NombaToken>.BreakDown(responseMessage, deserializedResponse);

            }
        }

        public async Task<ServiceResponseModel<NombaSubAccounts>> GetSubAccounts(string accountId, CancellationToken token = default)
        {
                var baseAddress =  new Uri($"{baseUrl}accounts");

                var authToken = await GetNombaToken(accountId, "3aa774bd-fc0d-4d3d-9a36-e646eb9c7efd", "D99ICD2n7XlouLOWYdykDiyTIggpK3sQBQdn1YhrozssXO3ULPrgA0uE+Yyf3yHXSQtf8iGcvRCcH89TRhxSeQ==");


                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {authToken.Data.access_token}");
                httpClient.DefaultRequestHeaders.Add("accountId", $"{accountId}");


                HttpResponseMessage responseMessage = await httpClient.GetAsync(baseAddress, token);

                string responseContent = await responseMessage.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(responseContent)) return ResponseBreaker<NombaSubAccounts>.BreakDown(responseMessage, new GlobalResponse<NombaSubAccounts>());

                var deserializedResponse =  System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<NombaSubAccounts>>(responseContent, options);

                return ResponseBreaker<NombaSubAccounts>.BreakDown(responseMessage, deserializedResponse);

            
        }

        // public async Task<NombaSubAccountResponse> GetNombaSubAccounts(CancellationToken token)
        // {

        //     var authToken = await GetNombaToken();
        //     using (httpClient = new HttpClient())
        //     {
        //         //var limit = 4;
        //         httpClient.BaseAddress = new Uri($"{baseUrl}accounts");
        //         //Uri uri = new Uri($"{baseUrl}accounts");

        //         httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //         httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {authToken.Data.access_token}");
        //         httpClient.DefaultRequestHeaders.Add("accountId", $"{acctId}");

        //         HttpResponseMessage responseMessage = await httpClient.GetAsync($"{httpClient.BaseAddress}");

        //         string responseContent = await responseMessage.Content.ReadAsStringAsync();

        //         var result = JsonConvert.DeserializeObject<NombaSubAccountResponse>(responseContent);

        //         //if (string.IsNullOrEmpty(responseContent)) return ResponseBreaker<NombaSubAccountResponse>.BreakDown(responseMessage, new GlobalResponse<NombaSubAccountResponse>());

        //         //var deserializedResponse =  System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<NombaSubAccountResponse>>(responseContent, options);

        //         return result; //ResponseBreaker<NombaSubAccountResponse>.BreakDown(responseMessage, deserializedResponse);

        //     }
        // }

        public async Task<bool> VerifyNombaTransaction(string accountId, string clientId, string secret, NombaTransactionRequest model)
        {
            
            if (model.transactionRef == null)
            {
                return false;
            }

            //var nomba = await 

            var authToken = await GetNombaToken(accountId, clientId, secret);
            using (httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri($"{baseUrl}transactions/accounts");

                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                httpClient.DefaultRequestHeaders.Add("accountId", $"{accountId}");
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {authToken.Data.access_token}");

                HttpResponseMessage response = await httpClient.PostAsJsonAsync($"{httpClient.BaseAddress}", model);

                var responseAsString = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.NoContent)
                {
                    return false;
                }

                if ((response.StatusCode == HttpStatusCode.OK) || (response.StatusCode == HttpStatusCode.Accepted))
                {
                    return true;
                }

                return false;
                
                
            }
        }


    }
}
