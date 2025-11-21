using Microsoft.AspNetCore.Mvc;
using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;
using SchoolClinicApp.Integration.SchoolClinicIntegration.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolClinicApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientHistoryController : ControllerBase
    {
        private readonly IPatientHistoryService _service;

        public PatientHistoryController(IPatientHistoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<PatientHistory>>> GetAllHistories()
        {
            var histories = await _service.GetAllHistories();
            return Ok(histories);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PatientHistory>> GetHistory(int id)
        {
            var history = await _service.GetHistory(id);
            if (history == null)
                return NotFound();
            return Ok(history);
        }

        [HttpPost]
        public async Task<ActionResult<PatientHistory>> PostHistory([FromBody] PatientHistory history)
        {
            var created = await _service.PostHistory(history);
            return Ok(created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PatientHistory>> PutHistory(int id, [FromBody] PatientHistory history)
        {
            var updated = await _service.PutHistory(id, history);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHistory(int id)
        {
            var success = await _service.DeleteHistory(id);
            if (!success) return BadRequest("Failed to delete history");
            return Ok("Deleted successfully");
        }
    }
}
