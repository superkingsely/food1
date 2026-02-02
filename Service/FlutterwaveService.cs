using AutoMapper;
using Entities.DataTransferObjects;
using Microsoft.Extensions.Configuration;
//using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Service.Contracts;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Entities.DataTransferObjects.Integrations.FlutterWave;
using MongoDB.Driver.Core.WireProtocol.Messages;
using System.Net;
using Entities.DataTransferObjects.Integrations.Bond;

namespace Service
{
    public class FlutterWaveService : IFlutterWaveService
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };

        private HttpClient _httpClient;
        private readonly string InitiateFlwTransaction;
        private readonly string verifyTransactionViaFlwUrl;
        private readonly string flwAuthenticationToken;

        public FlutterWaveService(IConfiguration configuration)
        {
            this.InitiateFlwTransaction = configuration.GetSection("Payments:FlutterWave:InitiateTransaction").Get<string>();
            this.verifyTransactionViaFlwUrl = configuration.GetSection("Payments:FlutterWave:CheckTransaction").Get<string>();
            this.flwAuthenticationToken = configuration.GetSection("Payments:FlutterWave:AuthenticationToken").Get<string>();
        }

        public async Task<ServiceResponseModel<InitializeFlwTransactionResponse>> InitiateTransaction(InitiateFlwTransaction model,string key, CancellationToken token)
        {

            using (_httpClient = new HttpClient())
            {

                Uri uri = new Uri($"{InitiateFlwTransaction}");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {key}");


                HttpResponseMessage res = await _httpClient.PostAsJsonAsync(uri, model, token);
                var response = await res.Content.ReadAsStringAsync();

                if (res.StatusCode == HttpStatusCode.NoContent)
                {
                    return null;
                }

                //var response = await res.Content.ReadAsStringAsync();

                if (res.StatusCode != HttpStatusCode.OK)
                    {
                        return null;

                    }

                    if(string.IsNullOrEmpty(response)) return ResponseBreaker<InitializeFlwTransactionResponse>.BreakDown(res, new GlobalResponse<InitializeFlwTransactionResponse>());

                    var deserializedResponse = System.Text.Json.JsonSerializer.Deserialize<GlobalResponse<InitializeFlwTransactionResponse>>(response, options);

                    return ResponseBreaker<InitializeFlwTransactionResponse>.BreakDown(res, deserializedResponse);
            }
        }

        public async Task<bool> VerifyFlwTransaction(string transactionReference, CancellationToken token)
        {

            using (_httpClient = new HttpClient())
            {
                Uri uri = new Uri($"{verifyTransactionViaFlwUrl}?tx_ref={transactionReference}");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                _httpClient.DefaultRequestHeaders.Add("Authorization", flwAuthenticationToken);


                HttpResponseMessage res = await _httpClient.GetAsync(uri, token);

                if (res.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    return false;
                }

                var response = await res.Content.ReadAsStringAsync();

                if ((res.StatusCode == System.Net.HttpStatusCode.OK))
                {
                    var deserialized = JsonSerializer.Deserialize<VerifyFlwTransactionDto>(response, options);

                    if(deserialized.Status != "success" && deserialized.Data.Status != "successful")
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