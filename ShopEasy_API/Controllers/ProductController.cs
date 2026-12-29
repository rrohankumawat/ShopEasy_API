using Microsoft.AspNetCore.Mvc;
using ShopEasy_API.DTO;
using ShopEasy_API.Repositories.Product;

namespace ShopEasy_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IProductRepository productRepository) : ControllerBase
    {
        [HttpGet("GetAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await productRepository.GetAllProducts();
            return StatusCode(products.StatusCode, products);
        }

        [HttpGet("GetProductById")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var products = await productRepository.GetProductById(id);
            return StatusCode(products.StatusCode, products);
        }

        [HttpPost("SaveProduct")]
        public async Task<IActionResult> CreateProduct([FromForm]CreateProductRequest dto)
        {
            var products = await productRepository.CreateProduct(dto);
            return StatusCode(products.StatusCode, products);
        }

        [HttpPut("EditProduct")]
        public async Task<IActionResult> UpdateProduct(UpdateProductRequest dto)
        {
            var products = await productRepository.UpdateProduct(dto);
            return StatusCode(products.StatusCode, products);
        }

        [HttpDelete("RemoveProduct")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var products = await productRepository.DeleteProduct(id);
            return StatusCode(products.StatusCode, products);
        }
    }
}
