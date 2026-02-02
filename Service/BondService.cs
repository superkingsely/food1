using AutoMapper;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.Bond;
using Entities.DataTransferObjects.Integrations.Mosaic;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Service.Contracts;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Service
{
    public class BondService : IBondService
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };

        private readonly string apiKey;
        private readonly string uniqueKey;
        private readonly string baseUrl;
        private HttpClient httpClient;

        public BondService(IConfiguration configuration)
        {
            apiKey = configuration.GetSection("Integrations:Bond:apiKey").Value;
            //uniqueKey = configuration.GetSection("Integrations:Bond:uniqueKey").Value;
            baseUrl = configuration.GetSection("Integrations:Bond:baseUrl").Value;
        }

        public async Task<CreateCustomerResponseDto> CreateCustomer(string merchantKey, CreateCustomerDto model, CancellationToken token)
        {
                using (httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri($"{baseUrl}client/create-merchant-customer");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Add("UniqueKey", merchantKey);

                    HttpResponseMessage response = await httpClient.PostAsJsonAsync($"{httpClient.BaseAddress}", model, token);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if (response.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        return null;

                    }

                    // return new ServiceResponseModel<string>()
                    // {
                  
                    //     Data = responseAsString,
                    // };

                    //if(string.IsNullOrEmpty(responseAsString)) return BondResponseBreaker<BondResponseDto>.BreakDown(response, new GlobalResponse<BondResponseDto>(), responseAsString);

                    // var deserializedResponse = JsonSerializer.Deserialize<GlobalResponse<BondResponseDto>>(responseAsString, options);

                    // return BondResponseBreaker<BondResponseDto>.BreakDown(response, deserializedResponse, responseAsString);

                    var result = JsonConvert.DeserializeObject<CreateCustomerResponseDto>(responseAsString);

                    return result;
                }
        }

        public async Task<ServiceResponseModel<CreateMerchantResponseDto>> CreateMerchant(CreateMerchantDto model, CancellationToken token)
        {
            
                using (httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri($"{baseUrl}client/create-merchant");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Add("UniqueKey", uniqueKey);

                    HttpResponseMessage response = await httpClient.PostAsJsonAsync($"{httpClient.BaseAddress}", model, token);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if(string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<CreateMerchantResponseDto>.BreakDown(response, new GlobalResponse<CreateMerchantResponseDto>());

                    // var deserializedResponse = JsonSerializer.Deserialize<GlobalResponse<CreateMerchantResponseDto>>(responseAsString, options);

                    // return ResponseBreaker<CreateMerchantResponseDto>.BreakDown(response, deserializedResponse);

                     dynamic json = JsonConvert.DeserializeObject(responseAsString);

                    return json;
                }
        }

        public async Task<BondResponseDto> AllocatePoints(AllocatePointsDto model, CancellationToken token)
        {
            
                using (httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri($"{baseUrl}client/allocate-points-to-customer");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));
                
                    httpClient.DefaultRequestHeaders.Add("Token", apiKey);
                    httpClient.DefaultRequestHeaders.Add("UniqueKey", model.MerchantId);

                    HttpResponseMessage response = await httpClient.PostAsJsonAsync($"{httpClient.BaseAddress}", model, token);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    var result = JsonConvert.DeserializeObject<BondResponseDto>(responseAsString);

                    return result;
                }
        }

        public async Task<GetCustomersResponseDto> GetCustomersByMerchant(string merchantId, string phone, CancellationToken token)
        {

            using (httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri($"{baseUrl}client/get-customer/{phone}");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));

                    httpClient.DefaultRequestHeaders.Add("UniqueKey", merchantId);

                    HttpResponseMessage response = await httpClient.GetAsync($"{httpClient.BaseAddress}", token);

                    var responseAsString = await response.Content.ReadAsStringAsync();
                    
                    var result = JsonConvert.DeserializeObject<GetCustomersResponseDto>(responseAsString);

                    // var customer = new SaveContent();

                    // foreach (var cust in result.Content)
                    // {
                    //     if (cust.Phone == phone)
                    //     {
                    //         customer = new SaveContent()
                    //         {
                    //             Phone = cust.Phone,
                    //             MerchantCustomerUid = cust.MerchantCustomerUid,
                    //             MerchantUid = cust.MerchantUid,
                    //             CustomerUid = cust.CustomerUid,
                    //             UserUid = cust.UserUid,
                    //             Points = cust.Points,
                    //             MerchantName = cust.MerchantName,
                    //             MembershipId = cust.MembershipId,
                    //             UserName = cust.UserName

                    //         };
                    //     }
                        
                    // }

                    return result;

                }
        }

        public async Task<ServiceResponseModel<BondResponseDto>> GetCustomerPointsBalance(CancellationToken token)
        {

            // Dictionary<string, object> parameters = new Dictionary<string, object>();

            // if (phoneNumber != null)
            //     parameters.Add("PhoneNumber", phoneNumber);

            // if (organizationId != null)
            //     parameters.Add("OrganizationId", organizationId);

            using (httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri($"{baseUrl}openapi/transactions/points-balance/ba2f7013-e9f0-4d66-ad53-b739630400ba");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));

                    httpClient.DefaultRequestHeaders.Add("Authorization", apiKey);

                    //string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                    HttpResponseMessage response = await httpClient.GetAsync($"{httpClient.BaseAddress}", token);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if(string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<BondResponseDto>.BreakDown(response, new GlobalResponse<BondResponseDto>());

                    // var deserializedResponse = JsonSerializer.Deserialize<GlobalResponse<BondResponseDto>>(responseAsString, options);

                    // return ResponseBreaker<BondResponseDto>.BreakDown(response, deserializedResponse);
                    dynamic json = JsonConvert.DeserializeObject(responseAsString);

                    return json;
                }
        }


    }
}
