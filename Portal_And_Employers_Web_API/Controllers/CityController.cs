using Microsoft.AspNetCore.Mvc;
using Entities;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Portal_And_Employers_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        // GET: api/<CityController>
        [HttpGet]
        public IEnumerable<City> Get()
        {
            try
            {
                using DBContext ctx = new();
                return ctx.Cities.ToList();
            }
            catch
            {
                throw new Exception("לא ניתן לגשת למסד הנתונים");
            }
        }

        // GET api/<CityController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<CityController>
        [HttpPost]
        public bool Post([FromBody] City value)
        {
            try
            {
                using DBContext ctx = new();
                ctx.Cities.Add(value);
                ctx.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
            ;
        }

        // PUT api/<CityController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CityController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
