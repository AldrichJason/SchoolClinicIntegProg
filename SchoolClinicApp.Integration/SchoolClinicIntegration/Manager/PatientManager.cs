using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Manager
{
    public class PatientManager : GenericManager<Patient>
    {
        public PatientManager(HttpClient httpClient, string baseURL, Patient requestBody)
            : base(httpClient, baseURL, requestBody)
        {
            _httpClient.DefaultRequestHeaders.Add("x-api-key", "reqres-free-v1");
        }
    }
}
