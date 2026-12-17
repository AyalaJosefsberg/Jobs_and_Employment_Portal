using BL;
using DALAPI;
using DTO;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Portal_And_Employers_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployerController : ControllerBase
    {
        public readonly EmployerBL _employerBL;
        public EmployerController(EmployerBL employerBL)
        {
            _employerBL = employerBL;
        }
        // GET: api/<EmployerController>
        [HttpGet]
        public IActionResult GetAll()
        {
            var employers = _employerBL.GetAllEmployers();
            if (employers == null)
                return NotFound("No employers found");
            return Ok(employers);
        }

        // GET api/<EmployerController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                var employer = _employerBL.GetEmployerById(id);
                if (employer == null)
                    return NotFound("Employer not found");
                return Ok(employer);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }

        }

        // POST api/<EmployerController>
        [HttpPost]
        public IActionResult Post([FromBody] EmployerDTO value)
        {
            bool success = _employerBL.AddEmployer(value);
            if (success)
                return Ok("Employer added successfully");
            return BadRequest("Failed to add employer");
        }

        // PUT api/<EmployerController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] EmployerDTO value)
        {
            try
            {
                bool success = _employerBL.UpdateEmployer(id, value);
                if (success)
                    return Ok("Employer updated successfully");
                return BadRequest("Failed to update employer");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        // DELETE api/<EmployerController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                bool succees = _employerBL.DeleteEmployer(id);
                if (succees)
                    return Ok("Employer deleted successfully");
                return NotFound("Employer not found or could not be deleted");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }

        }
    }
}
