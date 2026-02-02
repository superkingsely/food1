using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.Mosaic;
using Entities.DataTransferObjects.Integrations.Synergy;
using Microsoft.Extensions.Configuration;
using Service.Contracts;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Service
{
    public class MosaicService : IMosaicService
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };

        private readonly string bearerToken;
        private readonly string baseUrl;
        private HttpClient httpClient;

        public MosaicService(IConfiguration configuration)
        {
            bearerToken = configuration.GetSection("Integrations:Mosaic:bearerToken").Value;
            baseUrl = configuration.GetSection("Integrations:Mosaic:baseUrl").Value;
        }

        public async Task<ServiceResponseModel<SynergyMemberResponseDto>> CreateMember(CreateMemberDto model, CancellationToken token)
        {
            
                using (httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri($"{baseUrl}api/v1/Synergy/Members/");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Add("Authorization", bearerToken);

                    HttpResponseMessage response = await httpClient.PostAsJsonAsync($"{httpClient.BaseAddress}", model, token);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if(string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<SynergyMemberResponseDto>.BreakDown(response, new GlobalResponse<SynergyMemberResponseDto>());

                    var deserializedResponse = JsonSerializer.Deserialize<GlobalResponse<SynergyMemberResponseDto>>(responseAsString, options);

                    return ResponseBreaker<SynergyMemberResponseDto>.BreakDown(response, deserializedResponse);
                }
        }

        public async Task<ServiceResponseModel<FoodeaseOrderBookingResponseDto>> AssignOrderToBooking(FoodeaseOrderBookingRequestDto model, CancellationToken token)
        {
            using (httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri($"{baseUrl}api/v1/Synergy/Members/");

                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                httpClient.DefaultRequestHeaders.Add("Authorization", bearerToken);

                HttpResponseMessage response = await httpClient.PostAsJsonAsync($"{httpClient.BaseAddress}assign-foodease-order-to-member", model, token);

                var responseAsString = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<FoodeaseOrderBookingResponseDto>.BreakDown(response, new GlobalResponse<FoodeaseOrderBookingResponseDto>());

                var deserializedResponse = JsonSerializer.Deserialize<GlobalResponse<FoodeaseOrderBookingResponseDto>>(responseAsString, options);

                return ResponseBreaker<FoodeaseOrderBookingResponseDto>.BreakDown(response, deserializedResponse);
            }
        }
        
        public async Task<ServiceResponseModel<SynergyMemberResponseDto>> GetMemberByPhone(string phoneNumber, string organizationId, CancellationToken token)
        {

            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (phoneNumber != null)
                parameters.Add("PhoneNumber", phoneNumber);

            if (organizationId != null)
                parameters.Add("OrganizationId", organizationId);

            using (httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri($"{baseUrl}api/v1/Synergy/Members/get-by-phone/");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));

                    httpClient.DefaultRequestHeaders.Add("Authorization", bearerToken);

                    string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                    HttpResponseMessage response = await httpClient.GetAsync($"{httpClient.BaseAddress}?{queryString}", token);
                    //HttpResponseMessage response2 = "";

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if (response.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        parameters.Remove("PhoneNumber");

                        parameters.Add("PhoneNumber", "+" + phoneNumber);

                        string queryString2 = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                        HttpResponseMessage response2 = await httpClient.GetAsync($"{httpClient.BaseAddress}?{queryString}", token);

                        if(string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<SynergyMemberResponseDto>.BreakDown(response, new GlobalResponse<SynergyMemberResponseDto>()); 
                        var deserializedResponse2 = JsonSerializer.Deserialize<GlobalResponse<SynergyMemberResponseDto>>(responseAsString, options);

                        return ResponseBreaker<SynergyMemberResponseDto>.BreakDown(response, deserializedResponse2);
                        

                    }

                    if(string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<SynergyMemberResponseDto>.BreakDown(response, new GlobalResponse<SynergyMemberResponseDto>());

                    var deserializedResponse = JsonSerializer.Deserialize<GlobalResponse<SynergyMemberResponseDto>>(responseAsString, options);

                    return ResponseBreaker<SynergyMemberResponseDto>.BreakDown(response, deserializedResponse);
                }
        }

        public async Task<ServiceResponseModel<List<SynergyMembershipTierResponse>>> GetMemberbershipTiers(SynergyMembershipTierRequest model,  CancellationToken token)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (model.PerPage != null)
                parameters.Add("PageSize", model.PerPage);

            if (model.Page != null)
                parameters.Add("PageNumber", model.Page);

            if (model.OrganizationId != null)
                parameters.Add("OrganizationId", model.OrganizationId);

            if (model.MembershipGroupId != null)
                parameters.Add("MembershipGroupId", model.MembershipGroupId);

            if (model.DateFrom.HasValue)
                parameters.Add("MinDate", model.DateFrom);

            if (model.DateTo.HasValue)
                parameters.Add("MaxDate", model.DateTo);
            
                using (httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri($"{baseUrl}api/v1/Synergy/MembershipTiers/");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));

                    httpClient.DefaultRequestHeaders.Add("Authorization", bearerToken);

                    string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                    HttpResponseMessage response = await httpClient.GetAsync($"{httpClient.BaseAddress}?{queryString}", token);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if (string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<List<SynergyMembershipTierResponse>>.BreakDown(response, new GlobalResponse<List<SynergyMembershipTierResponse>>());

                    var deserializedResponse = JsonSerializer.Deserialize<GlobalResponse<List<SynergyMembershipTierResponse>>>(responseAsString, options);

                    return ResponseBreaker<List<SynergyMembershipTierResponse>>.BreakDown(response, deserializedResponse);
                }
        }

        public async Task<ServiceResponseModel<List<SynergyMembershipGroupResponse>>> GetMemberbershipGroups(SynergyMembershipGroupRequest model,  CancellationToken token)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (model.PerPage != null)
                parameters.Add("PageSize", model.PerPage);

            if (model.Page != null)
                parameters.Add("PageNumber", model.Page);

            if (model.OrganizationId != null)
                parameters.Add("OrganizationId", model.OrganizationId);

            if (model.DateFrom.HasValue)
                parameters.Add("MinDate", model.DateFrom);

            if (model.DateTo.HasValue)
                parameters.Add("MaxDate", model.DateTo);
            
                using (httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri($"{baseUrl}api/v1/Synergy/MembershipGroups/");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));

                    httpClient.DefaultRequestHeaders.Add("Authorization", bearerToken);

                    string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                    HttpResponseMessage response = await httpClient.GetAsync($"{httpClient.BaseAddress}?{queryString}", token);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if (string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<List<SynergyMembershipGroupResponse>>.BreakDown(response, new GlobalResponse<List<SynergyMembershipGroupResponse>>());

                    var deserializedResponse = JsonSerializer.Deserialize<GlobalResponse<List<SynergyMembershipGroupResponse>>>(responseAsString, options);

                    return ResponseBreaker<List<SynergyMembershipGroupResponse>>.BreakDown(response, deserializedResponse);
                }
        }

        public async Task<ServiceResponseModel<List<SynergyMembershipPlanResponse>>> GetMemberbershipPlans(SynergyMembershipPlanRequest model,  CancellationToken token)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (model.PerPage != null)
                parameters.Add("PageSize", model.PerPage);

            if (model.Page != null)
                parameters.Add("PageNumber", model.Page);

            if (model.OrganizationId != null)
                parameters.Add("OrganizationId", model.OrganizationId);

            if (model.LocationId != null)
                parameters.Add("LocationId", model.LocationId);

            if (model.MaximumAmount != null)
                parameters.Add("MaximumAmount", model.MaximumAmount);

            if (model.MinimumAmount != null)
                parameters.Add("MinimumAmount", model.MinimumAmount);

            if (model.MembershipGroupId != null)
                parameters.Add("MembershipGroupId", model.MembershipGroupId);

            if (model.MembershipTierId != null)
                parameters.Add("MembershipTierId", model.MembershipTierId);

            if (model.SearchByName != null)
                parameters.Add("SearchByName", model.SearchByName);

            if (model.SpaceId != null)
                parameters.Add("SpaceId", model.SpaceId);

            if (model.DateFrom.HasValue)
                parameters.Add("MinDate", model.DateFrom);

            if (model.DateTo.HasValue)
                parameters.Add("MaxDate", model.DateTo);
            
                using (httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri($"{baseUrl}api/v1/Synergy/MembershipPlans/");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));

                    httpClient.DefaultRequestHeaders.Add("Authorization", bearerToken);

                    string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                    HttpResponseMessage response = await httpClient.GetAsync($"{httpClient.BaseAddress}?{queryString}", token);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if (string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<List<SynergyMembershipPlanResponse>>.BreakDown(response, new GlobalResponse<List<SynergyMembershipPlanResponse>>());

                    var deserializedResponse = JsonSerializer.Deserialize<GlobalResponse<List<SynergyMembershipPlanResponse>>>(responseAsString, options);

                    return ResponseBreaker<List<SynergyMembershipPlanResponse>>.BreakDown(response, deserializedResponse);
                }
        }

        public async Task<ServiceResponseModel<List<MembershipBase>>> GetOrganizations(SynergyOrganizationRequest model,  CancellationToken token)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (model.PerPage != null)
                parameters.Add("PageSize", model.PerPage);

            if (model.Page != null)
                parameters.Add("PageNumber", model.Page);

            if (model.FindByName != null)
                parameters.Add("FindByName", model.FindByName);

            if (model.DateFrom.HasValue)
                parameters.Add("MinDate", model.DateFrom);

            if (model.DateTo.HasValue)
                parameters.Add("MaxDate", model.DateTo);
            
                using (httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri($"{baseUrl}api/v1/Synergy/Organizations/");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));

                    httpClient.DefaultRequestHeaders.Add("Authorization", bearerToken);

                    string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                    HttpResponseMessage response = await httpClient.GetAsync($"{httpClient.BaseAddress}?{queryString}", token);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if (string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<List<MembershipBase>>.BreakDown(response, new GlobalResponse<List<MembershipBase>>());

                    var deserializedResponse = JsonSerializer.Deserialize<GlobalResponse<List<MembershipBase>>>(responseAsString, options);

                    return ResponseBreaker<List<MembershipBase>>.BreakDown(response, deserializedResponse);
                }
        }

        public async Task<ServiceResponseModel<List<SynergyLocationResponse>>> GetLocations(SynergyLocationRequest model,  CancellationToken token)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (model.PerPage != null)
                parameters.Add("PageSize", model.PerPage);

            if (model.Page != null)
                parameters.Add("PageNumber", model.Page);

            if (model.OrganizationId != null)
                parameters.Add("OrganizationId", model.OrganizationId);

            if (model.SearchByName != null)
                parameters.Add("SearchByName", model.SearchByName);

            if (model.SearchByState != null)
                parameters.Add("SearchByState", model.SearchByState);

            if (model.DateFrom.HasValue)
                parameters.Add("MinDate", model.DateFrom);

            if (model.DateTo.HasValue)
                parameters.Add("MaxDate", model.DateTo);
            
                using (httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri($"{baseUrl}api/v1/Synergy/Locations/");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));

                    httpClient.DefaultRequestHeaders.Add("Authorization", bearerToken);

                    string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));

                    HttpResponseMessage response = await httpClient.GetAsync($"{httpClient.BaseAddress}?{queryString}", token);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if (string.IsNullOrEmpty(responseAsString)) return ResponseBreaker<List<SynergyLocationResponse>>.BreakDown(response, new GlobalResponse<List<SynergyLocationResponse>>());

                    var deserializedResponse = JsonSerializer.Deserialize<GlobalResponse<List<SynergyLocationResponse>>>(responseAsString, options);

                    return ResponseBreaker<List<SynergyLocationResponse>>.BreakDown(response, deserializedResponse);
                }
        }




    }
}
