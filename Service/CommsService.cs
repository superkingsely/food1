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
    public class CommsService : ICommsService
    {
        private readonly string BearerToken;
        private readonly string BaseUrl;
        private HttpClient _httpClient;

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };

        public CommsService(IRepositoryManager repositoryManager, IConfiguration configuration)
        {
            BearerToken = configuration.GetSection("CommsApi:bearerToken").Value;
            BaseUrl = configuration.GetSection("CommsApi:baseUrl").Value;
        }

        public async Task<bool> SendOTP(string recipient, CancellationToken token)
        {

            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (recipient != null)
                parameters.Add("Recipient", recipient);

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}api/EMails/send-otp");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", BearerToken);
                 
                string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));
                
                HttpResponseMessage response = await _httpClient.GetAsync($"{baseUrl}?{queryString}", token);
                
                var responseAsString = await response.Content.ReadAsStringAsync();


                //HttpResponseMessage response = await _httpClient.PostAsJsonAsync(baseUrl, emailDto, default);

                if (response.StatusCode == HttpStatusCode.OK)
                    return true;

                return false;
            }
        }

        public async Task<bool> VerifyOTP(string recipient, string OTP, CancellationToken token)
        {

            Dictionary<string, object> parameters = new Dictionary<string, object>();

            if (recipient != null)
                parameters.Add("Recipient", recipient);

            if (OTP != null)
                parameters.Add("OTP", OTP);

            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}api/EMails/verify-otp");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", BearerToken);
                 
                string queryString = string.Join("&", parameters.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value.ToString())}"));
                
                HttpResponseMessage response = await _httpClient.GetAsync($"{baseUrl}?{queryString}", token);
                
                var responseAsString = await response.Content.ReadAsStringAsync();


                //HttpResponseMessage response = await _httpClient.PostAsJsonAsync(baseUrl, emailDto, default);

                if (response.StatusCode == HttpStatusCode.OK)
                    return true;

                return false;
            }
        }

        public async Task<bool> SendEmail(SendEmailDto emailDto)
        {
            using (_httpClient = new HttpClient())
            {
                var baseUrl = new Uri($"{BaseUrl}api/EMails/send-via-mailjet");

                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                _httpClient.DefaultRequestHeaders.Add("Authorization", BearerToken);

                HttpResponseMessage response = await _httpClient.PostAsJsonAsync(baseUrl, emailDto, default);

                if (response.StatusCode == HttpStatusCode.OK)
                    return true;

                return false;
            }
        }

        public async Task<bool> SendEmailWithAttachment(SendEmailWithAttachmentsDto emailDto)
        {
            _httpClient = new HttpClient()
            {
                BaseAddress = new("https://fusion-comms.fusionintel.io/api/EMails/")
            };

            _httpClient.DefaultRequestHeaders.Add("Authorization", BearerToken);

            var stream = emailDto.Files[0].OpenReadStream();

            using var request = new HttpRequestMessage(HttpMethod.Post, "send-with-attachments-via-mailjet");

            using var content = new MultipartFormDataContent()
            {
                {new StreamContent(stream), "files", emailDto.Files[0].FileName },

                {new StringContent(emailDto.Subject), "Subject" },
                {new StringContent(emailDto.Message), "Message" },
                {new StringContent(emailDto.ReciepeintAddress), "ReciepeintAddress" }
            };

            request.Content = content;

            var response = await _httpClient.SendAsync(request);

            var resAsString = await response.Content.ReadAsStringAsync();
            if (response.StatusCode == HttpStatusCode.OK)
                return true;

            return false;
        }

        public async Task<bool> SendEmailWithAttachmentV2(SendEmailWithAttachmentsDto emailDto)
        {
            _httpClient = new HttpClient()
            {
                BaseAddress = new("https://fusion-comms.fusionintel.io/api/EMails/")
            };

            _httpClient.DefaultRequestHeaders.Add("Authorization", BearerToken);

            var stream = emailDto.Files[0].OpenReadStream();
            //

            using var request = new HttpRequestMessage(HttpMethod.Post, "send-with-attachments-via-mailjet");

            using var content = new MultipartFormDataContent()
            {
                {new StreamContent(stream), "files", emailDto.Files[0].FileName },

                {new StringContent(emailDto.Subject), "Subject" },
                {new StringContent(emailDto.Message), "Message" },
                {new StringContent(emailDto.IsHtml.ToString()), "IsHtml" },
                {new StringContent(emailDto.ReciepeintAddress), "ReciepeintAddress" }
            };

            request.Content = content;

            var response = await _httpClient.SendAsync(request);

            var resAsString = await response.Content.ReadAsStringAsync();
            if (response.StatusCode == HttpStatusCode.OK)
                return true;

            return false;
        }
    }
    
}
