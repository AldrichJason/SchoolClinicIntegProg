using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Services
{
    public interface IPatientService
    {
        Task<List<Patient>> GetAllPatients();
        Task<Patient> GetPatient(int id);
    }
}
