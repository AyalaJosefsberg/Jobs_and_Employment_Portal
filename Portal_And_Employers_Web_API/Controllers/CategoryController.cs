using BL;
using Entities;
using Jobs_and_Employment_Portal;
using Microsoft.AspNetCore.Mvc;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Portal_And_Employers_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryBL _bl = new();
        // GET: api/<CategoryController>
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_bl.GetAllCategories());
        }

        // GET api/<CategoryController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<CategoryController>
        [HttpPost]
        public IActionResult Add(Category category)
        {
            bool succees = _bl.AddCategory(category);
            if(succees)
                return StatusCode(201, "Category added successfully");
            return BadRequest("Failed to add category");
        }

        // PUT api/<CategoryController>/5
        [HttpPut("{id}")]
        public IActionResult Put(Category category)
        {
            bool success = _bl.UpdateCategory(category);
            if(success)
                return Ok("Category updated successfully");
            return BadRequest("Failed to update category");
        }

        // DELETE api/<CategoryController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool succees = _bl.DeleteCategory(id);
            if (succees)
                return Ok("Category deleted successfully");
            return NotFound("Category not found or could not be deleted");
        }
    }
}
