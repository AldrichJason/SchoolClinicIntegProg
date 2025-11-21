using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Services
{
    public interface IPatientHistoryService
    {
        Task<List<PatientHistory>> GetAllHistories();
        Task<PatientHistory> GetHistory(int id);
        Task<PatientHistory> PostHistory(PatientHistory history);
        Task<PatientHistory> PutHistory(int id, PatientHistory history);
        Task<bool> DeleteHistory(int id);
    }
}
