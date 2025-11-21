using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Manager
{
    public class PatientHistoryManager : GenericManager<PatientHistory>
    {
        public PatientHistoryManager(HttpClient httpClient, string baseURL, PatientHistory requestBody)
           : base(httpClient, baseURL, requestBody)
        {
            _httpClient.DefaultRequestHeaders.Add("x-api-key", "reqres-free-v1");
        }
    }
}
