using Microsoft.AspNetCore.Mvc;
using Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Portal_And_Employers_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateController : ControllerBase
    {
        // GET: api/<CandidateController>
        [HttpGet]
        public IEnumerable<Candidate> Get()
        {
            try
            {
                using DBContext ctx = new();
                return ctx.Candidates.ToList();
            }
            catch
            {
                throw new Exception("לא ניתן לגשת למסד הנתונים");
            }
            ;
        }

        // GET api/<CandidateController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<CandidateController>
        [HttpPost]
        public bool Post([FromBody] Candidate value)
        {
            try
            {
                using DBContext ctx = new();
                ctx.Candidates.Add(value);
                ctx.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
            ;
        }

        // PUT api/<CandidateController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CandidateController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
