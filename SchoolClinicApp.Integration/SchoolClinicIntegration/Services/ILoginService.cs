using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Services
{
    public interface ILoginService
    {
        Task<LoginResponseWithRole> LoginAsync(LoginRequest request);
    }
    public class LoginResponseWithRole : LoginResponse
    {
        public string Role { get; set; }     // Admin, Nurse, Doctor, Student, Employee
        public string Email { get; set; }
    }
}