using Microsoft.AspNetCore.Mvc;
using Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Portal_And_Employers_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployerController : ControllerBase
    {
        // GET: api/<EmployerController>
        [HttpGet]
        public IEnumerable<Employer> Get()
        {
            try
            {
                using DBContext ctx = new();
                return ctx.Employers.ToList();
            }
            catch
            {
                throw new Exception("לא ניתן לגשת למסד הנתונים");
            }
            ;
        }

        // GET api/<EmployerController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<EmployerController>
        [HttpPost]
        public bool Post([FromBody] Employer value)
        {
            try
            {
                using DBContext ctx = new();
                ctx.Employers.Add(value);
                ctx.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            };
        }

        // PUT api/<EmployerController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<EmployerController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
