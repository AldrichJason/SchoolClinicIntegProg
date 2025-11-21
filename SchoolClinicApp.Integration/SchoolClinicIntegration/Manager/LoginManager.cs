using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Manager
{
    public class LoginManager
    {
        private readonly HttpClient _httpClient;
        private readonly string _loginUrl;
        private readonly LoginRequest _requestBody;

        public LoginManager(HttpClient client, LoginRequest requestBody)
        {
            _httpClient = client;

            if (!_httpClient.DefaultRequestHeaders.Contains("x-api-key"))
                _httpClient.DefaultRequestHeaders.Add("x-api-key", "reqres-free-v1");

            _loginUrl = "https://reqres.in/api/login";
            _requestBody = requestBody;
        }

        public async Task<LoginResponse> Login()
        {
            var json = JsonSerializer.Serialize(_requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_loginUrl, content);
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Login failed: invalid email or password.");
            }

            return JsonSerializer.Deserialize<LoginResponse>(responseString);
        }
    }
}
