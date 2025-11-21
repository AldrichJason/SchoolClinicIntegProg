using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Services
{
    public class PatientService : IPatientService
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl = "https://reqres.in/api/patients";

        public PatientService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Patient>> GetAllPatients()
        {
            var response = await _http.GetAsync(_baseUrl);
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiListResponse<Patient>>(json);
            return result?.Data ?? new List<Patient>();
        }

        public async Task<Patient> GetPatient(int id)
        {
            var response = await _http.GetAsync($"{_baseUrl}/{id}");
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiSingleResponse<Patient>>(json);
            return result?.Data;
        }
    }
}
