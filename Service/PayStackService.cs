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
using Entities.DataTransferObjects.Integrations.PayStack;
using MongoDB.Driver.Core.WireProtocol.Messages;
using System.Net;
using Contracts;

namespace Service
{
    public class PayStackService : IPayStackService
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };

        //private readonly string checkTransaction;
        private readonly IRepositoryManager _repositoryManager;
        private readonly string secret_Key;
        private readonly string baseUrl;
        private readonly string subAccount;
        private HttpClient httpClient;

        public PayStackService(IRepositoryManager repositoryManager, IConfiguration configuration)
        {
            _repositoryManager = repositoryManager;
            secret_Key = configuration.GetSection("Payments:PayStack:Secret_Key").Value;
            baseUrl = configuration.GetSection("Payments:PayStack:baseUrl").Value;
            subAccount = configuration.GetSection("Payments:PayStack:SubAccountCode").Value;
        }

        //public async Task<bool> Webhook(PaymentRequest request, CancellationToken token)
        //{
        //    if(request is null)
        //    {
        //        return false;
        //    }

        //    if (await VerifyTransaction(request., token) is false)
        //    {
        //        return false;
        //    }

        //    return await FinalizeTransaction(request.Data.Tx_ref, token);
        //}

        public async Task<ServiceResponseModel<PaymentResponse>> InitializePayment(string accountId, PaymentRequest model)
        {
                using (httpClient = new HttpClient())
                {
                    var account = await _repositoryManager.NombaAccount.GetNombaAccount(accountId, false);
                    //model.Subaccount = subAccount;

                    Uri uri = new Uri($"{baseUrl}transaction/initialize");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {account.Data.AuthToken}");

                    HttpResponseMessage response = await httpClient.PostAsJsonAsync(uri, model);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if (response.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        return null;

                    }

                    if(string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<PaymentResponse>.BreakDown(response, new GlobalResponse<PaymentResponse>());

                    var deserializedResponse = System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<PaymentResponse>>(responseAsString, options);

                    return ResponseBreaker<PaymentResponse>.BreakDown(response, deserializedResponse);

                    // var result = JsonConvert.DeserializeObject<PaymentResponse>(responseAsString);

                    // return result;
                }
        }

        public async Task<bool> VerifyTransaction(string accountId, string transactionReference, CancellationToken token)
        {
            using (httpClient = new HttpClient())
            {
                var account = await _repositoryManager.NombaAccount.GetNombaAccount(accountId, false);

                Uri uri = new Uri($"{baseUrl}transaction/verify/{transactionReference}");

                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {account.Data.AuthToken}");

                HttpResponseMessage response = await httpClient.GetAsync(uri, token);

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

                //if (response.StatusCode != System.Net.HttpStatusCode.OK)
                //{
                //    return null;

                //}

                //if (string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<PaymentResponse>.BreakDown(response, new GlobalResponse<PaymentResponse>());

                //var deserializedResponse = System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<PaymentResponse>>(responseAsString, options);

                //return ResponseBreaker<PaymentResponse>.BreakDown(response, deserializedResponse);

                // var result = JsonConvert.DeserializeObject<PaymentResponse>(responseAsString);

                // return result;
            }
        }


        //CREATE CUSTOMER AND ASSIGN DEDICATED VIRTUAL ACCOUNT
        public async Task<ServiceResponseModel<AssignResponse>> AssignDVA(string authToken, AssignDVA model)
        {
            using (httpClient = new HttpClient())
            {
                //var account = await _repositoryManager.NombaAccount.GetNombaAccount(accountId, false);

                Uri uri = new Uri($"{baseUrl}dedicated_account/assign");

                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {authToken}");

                HttpResponseMessage response = await httpClient.PostAsJsonAsync(uri, model);

                var responseAsString = await response.Content.ReadAsStringAsync();

                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    return null;

                }

                if (string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<AssignResponse>.BreakDown(response, new GlobalResponse<AssignResponse>());

                var deserializedResponse = System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<AssignResponse>>(responseAsString, options);

                return ResponseBreaker<AssignResponse>.BreakDown(response, deserializedResponse);

                // var result = JsonConvert.DeserializeObject<PaymentResponse>(responseAsString);

                // return result;
            }
        }


        //DVA - FETCH CUSTOMER BY EMAIL OR CODE
        public async Task<ServiceResponseModel<PaystackCustomerResponse>> FetchCustomer(string email)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(email))
                parameters.Add("Email", email);

            // if (!string.IsNullOrWhiteSpace(code))
            //     parameters.Add("Code", code);

            using (httpClient = new HttpClient())
            {
                Uri uri = new Uri($"{baseUrl}api/customer/");

                var account = await _repositoryManager.NombaAccount.GetNombaAccount("", false);

                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                httpClient.DefaultRequestHeaders.Add("Authorization", account.Data.ClientSecret);

                HttpResponseMessage response = await httpClient.GetAsync($"{baseUrl}?{queryString}");
                var responseAsString = await response.Content.ReadAsStringAsync();


                if (string.IsNullOrEmpty(responseAsString))
                    return ResponseBreaker<PaystackCustomerResponse>.BreakDown(response, new GlobalResponse<PaystackCustomerResponse>());

                // Parse as JObject first to check structure
                var jsonObject = JObject.Parse(responseAsString);
                bool success = jsonObject["success"]?.ToObject<bool>() ?? false;
                string message = jsonObject["message"]?.ToString() ?? string.Empty;

                if (success == false)
                {
                    return new ServiceResponseModel<PaystackCustomerResponse>
                    {
                        Status = ResponseStatus.Failed,
                        Message = message,
                        Data = null,
                        //Errors = success ? new List<string>() : new List<string> { message }
                    };
                }

                // Has data property, deserialize normally
                var paystackResponse = JsonConvert.DeserializeObject<GlobalResponse<PaystackCustomerResponse>>(responseAsString);

                return new ServiceResponseModel<PaystackCustomerResponse>
                {
                    Status = ResponseStatus.Success,
                    Data = paystackResponse.Data,
                    Message = paystackResponse.Data.Message,
                    //Errors = whatsappResponse.Errors?.Select(e => e.Message).ToList() ?? new List<string>()
                };

            }
        }

        //Create Split Code For DVA
        public async Task<ServiceResponseModel<GetSplitCodeDto>> SplitCode(string authToken, SplitCode model)
        {
            using (httpClient = new HttpClient())
            {
                //var account = await _repositoryManager.NombaAccount.GetNombaAccount(accountId, false);

                Uri uri = new Uri($"{baseUrl}/split");

                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {authToken}");

                HttpResponseMessage response = await httpClient.PostAsJsonAsync(uri, model);

                var responseAsString = await response.Content.ReadAsStringAsync();

                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    return null;

                }

                if (string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<GetSplitCodeDto>.BreakDown(response, new GlobalResponse<GetSplitCodeDto>());

                var deserializedResponse = System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<GetSplitCodeDto>>(responseAsString, options);

                return ResponseBreaker<GetSplitCodeDto>.BreakDown(response, deserializedResponse);

                // var result = JsonConvert.DeserializeObject<PaymentResponse>(responseAsString);

                // return result;
            }
        }

        public async Task<bool> OldVerifyTransaction(string transactionReference, CancellationToken token)
        {

            using (httpClient = new HttpClient())
            {
                Uri uri = new Uri($"{baseUrl}/{transactionReference}");

                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("Authorization", secret_Key);


                HttpResponseMessage res = await httpClient.GetAsync(uri, token);

                if (res.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    return false;
                }

                var response = await res.Content.ReadAsStringAsync();

                if ((res.StatusCode == System.Net.HttpStatusCode.OK))
                {
                    var deserialized = System.Text.Json.JsonSerializer.Deserialize<VerifyResponse>(response, options);

                    if(deserialized == null && deserialized.Data.Status != "success")
                    {
                        return false;
                    }

                    return true;
                }

                return false;
            }
        }


    }
}
