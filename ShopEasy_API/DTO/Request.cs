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
}
