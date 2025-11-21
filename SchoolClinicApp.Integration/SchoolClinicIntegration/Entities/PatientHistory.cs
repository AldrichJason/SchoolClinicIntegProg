using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Entities
{
    public class PatientHistory
    {
        public int PatientHistoryId { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public int NurseId { get; set; }
        [JsonIgnore]
        public User Nurse { get; set; }
        public DateTime DateOfVisit { get; set; }
        public string Reason { get; set; }
        public string Treatment { get; set; }
    }
}
