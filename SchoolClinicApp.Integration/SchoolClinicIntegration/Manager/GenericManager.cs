using System.Text;
using System.Text.Json;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Manager
{
    public class GenericManager<T> : IGenericManager<T> where T : class
    {
        protected readonly HttpClient _httpClient;
        protected readonly string _baseURL;
        protected readonly T _requestBody;

        public GenericManager(HttpClient httpClient, string baseURL, T requestBody)
        {
            _httpClient = httpClient;
            _baseURL = baseURL;
            _requestBody = requestBody;
        }

        public async Task<T> Get(int id)
        {
            var response = await _httpClient.GetAsync($"{_baseURL}/{id}");
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(json);
        }
        public async Task<List<T>> GetAll()
        {
            var response = await _httpClient.GetAsync(_baseURL);
            var responseString = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<T>>(responseString);
        }
        public async Task<T> Put()
        {
            var json = JsonSerializer.Serialize(_requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(_baseURL, content);
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<T>(responseString);

            return responseJson;
        }
        public async Task<T> Post()
        {
            var json = JsonSerializer.Serialize(_requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_baseURL, content);
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<T>(responseString);

            return responseJson;
        }

        public async Task<T> Patch(int id)
        {
            var json = JsonSerializer.Serialize(_requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage(HttpMethod.Patch, $"{_baseURL}/{id}")
            {
                Content = content
            };

            var response = await _httpClient.SendAsync(request);
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<T>(responseString);

            return responseJson;
        }

        public async Task<bool> Delete(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_baseURL}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
