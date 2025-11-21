using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Entities
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string PatientType { get; set; }
        public StudentInfo? StudentInfo { get; set; }
        public EmployeeInfo? EmployeeInfo { get; set; }
        public GuardianInfo? Guardian { get; set; }
        public ICollection<PatientHistory>? PatientHistory { get; set; }
    }
}
