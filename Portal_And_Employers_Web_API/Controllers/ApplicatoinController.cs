using Microsoft.AspNetCore.Mvc;
using Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Portal_And_Employers_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicatoinController : ControllerBase
    {
        // GET: api/<ApplicatoinController>
        [HttpGet]
        public IEnumerable<JobApplication> Get()
        {
            try
            {
                using DBContext ctx = new();
                return ctx.Applications.ToList();
            }
            catch
            {
                throw new Exception("לא ניתן לגשת למסד הנתונים");
            }
        }

        // GET api/<ApplicatoinController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ApplicatoinController>
        [HttpPost]
        public bool Post([FromBody] JobApplication value)
        {
            try
            {
                using DBContext ctx = new();
                ctx.Applications.Add(value);
                ctx.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
            ;
        }

        // PUT api/<ApplicatoinController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ApplicatoinController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
