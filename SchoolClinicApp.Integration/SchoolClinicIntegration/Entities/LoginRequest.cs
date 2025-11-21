using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolClinicApp.Integration.SchoolClinicIntegration.Entities
{
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }

    }
    public class LoginResponse
    {
        public string Token { get; set; }
    }
}
