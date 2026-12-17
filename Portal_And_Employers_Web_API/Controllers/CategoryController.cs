using BL;
using Entities;
using Microsoft.AspNetCore.Mvc;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Portal_And_Employers_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        public readonly CategoryBL _categoryBL;
        public CategoryController(CategoryBL categoryBL)
        {
            _categoryBL = categoryBL;
        }
        // GET: api/<CategoryController>
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_categoryBL.GetAllCategories());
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
            bool succees = _categoryBL.AddCategory(category);
            if(succees)
                return StatusCode(201, "Category added successfully");
            return BadRequest("Failed to add category");
        }

        // PUT api/<CategoryController>/5
        [HttpPut("{id}")]
        public IActionResult Put(Category category)
        {
            bool success = _categoryBL.UpdateCategory(category);
            if(success)
                return Ok("Category updated successfully");
            return BadRequest("Failed to update category");
        }

        // DELETE api/<CategoryController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool succees = _categoryBL.DeleteCategory(id);
            if (succees)
                return Ok("Category deleted successfully");
            return NotFound("Category not found or could not be deleted");
        }
    }
}
