using System.ComponentModel.DataAnnotations;

namespace ShopEasy_API.DTO
{
    public class CreateCategoryRequest
    {
        [Required]
        public string CategoryName { get; set; }
        [Required]
        public string CategoryDescription { get; set; }
    }

    public record UpdateCategoryRequest(
        [Required]int CategoryId, [Required] string CategoryName, 
        [Required] string CategoryDescription);

    public record CreateProductRequest([Required] string Name, [Required] string Description, [Required] decimal Price,
        [Required] int Stock, [Required] int CategoryId, [Required] List<IFormFile> ImageFiles);

    public record UpdateProductRequest([Required] string Name, [Required] string Description, [Required] decimal Price,
        [Required] int Stock, [Required] int CategoryId, [Required] int ProductId);
}
