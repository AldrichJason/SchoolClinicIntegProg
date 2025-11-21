using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Services
{
    public class UserService : IUserService
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl = "https://reqres.in/api/users";

        public UserService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<User>> GetAllUsers()
        {
            var response = await _http.GetAsync(_baseUrl);
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiListResponse<User>>(json);
            return result?.Data ?? new List<User>();
        }

        public async Task<User> GetUser(int id)
        {
            var response = await _http.GetAsync($"{_baseUrl}/{id}");
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiSingleResponse<User>>(json);
            return result?.Data;
        }

        public async Task<User> PostUser(User user)
        {
            var json = JsonSerializer.Serialize(user);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _http.PostAsync(_baseUrl, content);
            var resultJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiSingleResponse<User>>(resultJson);
            return result?.Data;
        }

        public async Task<User> PutUser(int id, User user)
        {
            var json = JsonSerializer.Serialize(user);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _http.PutAsync($"{_baseUrl}/{id}", content);
            var resultJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiSingleResponse<User>>(resultJson);
            return result?.Data;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var response = await _http.DeleteAsync($"{_baseUrl}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
