using BiletApi.models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BiletApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<ActionResult<List<Patient>>> GetAll()
        {
            return await DbContext.dbContext.LoadList<List<Patient>>(DbContext.dbContext.patientPath);
        }
        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<Patient>> GetById(int id)
        {
            var patients = await DbContext.dbContext.LoadList<List<Patient>>(DbContext.dbContext.patientPath);
            var patient = patients.FirstOrDefault(u=> u.id == id);
            if (patient == null)
            {
                return NotFound();
            }
            return patient;
        }
        [HttpPost("Create")]
        public async Task<ActionResult> Create(Patient patient)
        {
            if (!ModelState.IsValid || DbContext.dbContext.patients.Any(u=> u.phone == patient.phone) || patient.sumPay < 0)
            {
                return BadRequest();
            }
            patient.id = DbContext.dbContext.patients.Count() >= 1 ? DbContext.dbContext.patients.Max(u=> u.id)+ 1 : 1;
            DbContext.dbContext.patients.Add(patient);
            await DbContext.dbContext.SaveList(DbContext.dbContext.patientPath, DbContext.dbContext.patients);
            return CreatedAtAction(nameof(GetById), new {id = patient.id}, patient);
        }
        [HttpPut("Change")]
        public async Task<ActionResult> Change(Patient patient)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var old_patient = DbContext.dbContext.patients.FirstOrDefault(u=> u.id == patient.id);
            if (old_patient == null)
            {
                return NotFound();
            }
            old_patient.phone = patient.phone;
            old_patient.address = patient.address;
            old_patient.sumPay = patient.sumPay;
            old_patient.name = patient.name;
            old_patient.surname = patient.surname;
            old_patient.middlename = patient.middlename;
            await DbContext.dbContext.SaveList(DbContext.dbContext.patientPath, DbContext.dbContext.patients);
            return NoContent();
        }
        [HttpDelete("Delete")]
        public async Task<ActionResult> Delete(int id)
        {
            var patient = DbContext.dbContext.patients.FirstOrDefault(u=> u.id == id);
            if (patient == null)
            {
                return NotFound();
            }
            DbContext.dbContext.patients.Remove(patient);
            await DbContext.dbContext.SaveList(DbContext.dbContext.patientPath, DbContext.dbContext.patients);
            return NoContent();
        }
    }
}
