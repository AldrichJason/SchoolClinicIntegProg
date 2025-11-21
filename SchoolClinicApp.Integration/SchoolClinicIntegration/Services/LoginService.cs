using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;
using SchoolClinicApp.Integration.SchoolClinicIntegration.Manager;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Services
{
    public class LoginService : ILoginService
    {
        private readonly HttpClient _http;

        public LoginService(HttpClient http)
        {
            _http = http;
        }

        public async Task<LoginResponseWithRole> LoginAsync(LoginRequest request)
        {
            var loginManager = new LoginManager(_http, request);
            var loginResult = await loginManager.Login();

            string role = request.Email.ToLower() switch
            {
                "admin@mail.com" => "Admin",
                "nurse@mail.com" => "Nurse",
                "doctor@mail.com" => "Doctor",
                "student@mail.com" => "Student",
                "employee@mail.com" => "Employee",
                _ => "Unknown"
            };

            return new LoginResponseWithRole
            {
                Token = loginResult.Token,
                Email = request.Email,
                Role = role
            };
        }
    }
}
