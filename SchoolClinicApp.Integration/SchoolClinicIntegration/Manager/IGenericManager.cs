using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Manager
{
    public interface IGenericManager<T> where T : class
    {
        Task<T> Get(int id);
        Task<List<T>> GetAll();
        Task<T> Put();
        Task<T> Post();
        Task<T> Patch(int id);
        Task<bool> Delete(int id);
    }
}
