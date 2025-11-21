using System.Collections.Generic;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Entities
{
    public class ApiSingleResponse<T>
    {
        public T Data { get; set; }
    }

    public class ApiListResponse<T>
    {
        public List<T> Data { get; set; }
    }
}
