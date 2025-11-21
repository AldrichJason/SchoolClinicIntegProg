using Microsoft.AspNetCore.Mvc;
using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;
using SchoolClinicApp.Integration.SchoolClinicIntegration.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolClinicApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _service;

        public PatientController(IPatientService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Patient>>> GetAllPatients()
        {
            var patients = await _service.GetAllPatients();
            return Ok(patients);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Patient>> GetPatient(int id)
        {
            var patient = await _service.GetPatient(id);
            if (patient == null)
                return NotFound();
            return Ok(patient);
        }
    }
}
