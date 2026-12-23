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
            return StatusCode(data.StatusCode, data);
        }

        [HttpGet("GetCategoryById")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var data = await categoryRepository.GetCategoryById(id);
            return StatusCode(data.StatusCode, data);
        }


        [HttpPost("CreateCategory")]
        public async Task<IActionResult> CreateCategory(CreateCategoryRequest dto)
        {
            var data = await categoryRepository.CreateCategory(dto);
            return StatusCode(data.StatusCode, data);
        }


        [HttpPut("UpdateCategory")]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryRequest req)
        {
            var data = await categoryRepository.UpdateCategory(req);
            return StatusCode(data.StatusCode, data);
        }

        [HttpDelete("DeleteCategory")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var data = await categoryRepository.DeleteCategory(id);
            return StatusCode(data.StatusCode, data);
        }
    }
}
