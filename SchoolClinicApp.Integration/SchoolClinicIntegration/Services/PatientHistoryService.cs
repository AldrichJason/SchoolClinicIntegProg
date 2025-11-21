using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;
using System.Text.Json;
using System.Text;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Services
{
    public class PatientHistoryService : IPatientHistoryService
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl = "https://reqres.in/api/patientHistory";

        public PatientHistoryService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<PatientHistory>> GetAllHistories()
        {
            var response = await _http.GetAsync(_baseUrl);
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiListResponse<PatientHistory>>(json);
            return result?.Data ?? new List<PatientHistory>();
        }

        public async Task<PatientHistory> GetHistory(int id)
        {
            var response = await _http.GetAsync($"{_baseUrl}/{id}");
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiSingleResponse<PatientHistory>>(json);
            return result?.Data;
        }

        public async Task<PatientHistory> PostHistory(PatientHistory history)
        {
            var json = JsonSerializer.Serialize(history);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PostAsync(_baseUrl, content);
            var resultJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiSingleResponse<PatientHistory>>(resultJson);
            return result?.Data;
        }

        public async Task<PatientHistory> PutHistory(int id, PatientHistory history)
        {
            var json = JsonSerializer.Serialize(history);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PutAsync($"{_baseUrl}/{id}", content);
            var resultJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiSingleResponse<PatientHistory>>(resultJson);
            return result?.Data;
        }

        public async Task<bool> DeleteHistory(int id)
        {
            var response = await _http.DeleteAsync($"{_baseUrl}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
