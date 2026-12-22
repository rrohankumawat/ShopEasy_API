using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopEasy_API.DTO;
using ShopEasy_API.Repositories.Category;

namespace ShopEasy_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController(ICategoryRepository categoryRepository) : ControllerBase
    {
        [HttpGet("GetAllCategories")]
        public async Task<IActionResult> GetAllProductsAsync()
        {
            var data = await categoryRepository.GetAllCategories();
            if(data.Count == 0)
            {
                return NotFound("No Category Found");
            }

            return Ok(data);
        }

        [HttpGet("GetCategoryById")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var data = await categoryRepository.GetCategoryById(id);

            if(data is null)
            {
                return NotFound("No Category Found");
            }

            return Ok(data);
        }


        [HttpPost("CreateCategory")]
        public async Task<IActionResult> CreateCategory(CreateCategoryRequest dto)
        {
            var data = await categoryRepository.CreateCategory(dto);

            if(data == 1)
            {
                return Ok("Category Already Exists With Same Name");
            }
            else if(data == 2)
            {
                return Ok("Category Saved Successfully");
            }
            else
            {
                return Ok("Something Went Wrong");
            }
        }


        [HttpPut("UpdateCategory")]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryRequest req)
        {
            var data = await categoryRepository.UpdateCategory(req);

            if (data == 1)
            {
                return Ok("Category Not Exists.");
            }
            else if (data == 2)
            {
                return Ok("Category Updated Successfully");
            }
            else
            {
                return Ok("Something Went Wrong");
            }
        }

        [HttpDelete("DeleteCategory")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var data = await categoryRepository.DeleteCategory(id);

            if(data == 1)
            {
                return Ok("Category Deleted Successfully");
            }            
            else
            {
                return Ok("Something Went Wrong");
            }
        }
    }
}
