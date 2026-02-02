using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.Synergy;
using Microsoft.Extensions.Configuration;
using Service.Contracts;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Service
{
    public class WhatsappNotifService : IWhatsappNotifService
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };

        private readonly string bearerToken;
        private readonly string baseUrl;
        private HttpClient httpClient;

        public WhatsappNotifService(IConfiguration configuration)
        {
            bearerToken = configuration.GetSection("Integrations:Notifications:bearerToken").Value;
            baseUrl = configuration.GetSection("Integrations:Notifications:baseUrl").Value;
        }

        public async Task<ServiceResponseModel<bool>> SendNotification(SendOrderNotifDto model)
        {
            
                using (httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri($"{baseUrl}api/v1/Notification/send-notif");

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Add("Authorization", bearerToken);

                    HttpResponseMessage response = await httpClient.PostAsJsonAsync($"{httpClient.BaseAddress}", model);

                    var responseAsString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        return new ServiceResponseModel<bool>
                        {
                            Status = ResponseStatus.Success,
                            Message = "Notification sent successfully",
                            Data = true
                        };
                    }
                    else
                    {
                        return new ServiceResponseModel<bool>
                        {
                            Status = ResponseStatus.Failed,
                            Message = "Failed",
                            Data = false
                        };
                    }
                }
        }

        




    }
}
