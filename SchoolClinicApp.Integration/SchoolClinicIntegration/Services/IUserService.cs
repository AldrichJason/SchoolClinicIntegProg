using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Services
{
    public interface IUserService
    {
        Task<List<User>> GetAllUsers();
        Task<User> GetUser(int id);
        Task<User> PostUser(User user);
        Task<User> PutUser(int id, User user);
        Task<bool> DeleteUser(int id);
    }
}
