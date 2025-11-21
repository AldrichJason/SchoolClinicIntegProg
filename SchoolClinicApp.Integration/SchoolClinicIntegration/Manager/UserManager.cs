using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Manager
{
    public class UserManager : GenericManager<User>
    {
        public UserManager(HttpClient httpClient, string baseURL, User requestBody)
            : base(httpClient, baseURL, requestBody)
        {
            if (!httpClient.DefaultRequestHeaders.Contains("x-api-key"))
            {
                httpClient.DefaultRequestHeaders.Add("x-api-key", "reqres-free-v1");
            }
        }
    }
}
