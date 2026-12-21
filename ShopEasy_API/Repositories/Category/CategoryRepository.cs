using Microsoft.EntityFrameworkCore;
using ShopEasy_API.Data;
using ShopEasy_API.DTO;
using ShopEasy_API.Models;

namespace ShopEasy_API.Repositories.Category
{
    public interface ICategoryRepository
    {
        Task<List<Models.Category>> GetAllCategories();
        Task<Models.Category> GetCategoryById(int id);
        Task<int> CreateCategory(CreateCategoryRequest request);
        Task<int> UpdateCategory(UpdateCategoryRequest req);
        Task<int> DeleteCategory(int id);
    }

    public class CategoryRepository(AppDbContext _context) : ICategoryRepository
    {
        public async Task<List<Models.Category>> GetAllCategories()
        {
            var data = await _context.Categories.Where(x=> !x.IsDeleted).ToListAsync();
            return data;
        }

        public async Task<Models.Category> GetCategoryById(int id)
        {
            var data = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            return data;
        }

        public async Task<int> CreateCategory(CreateCategoryRequest request)
        {
            try
            {
                var existing = await _context.Categories.AnyAsync(x => x.Name == request.CategoryName);

                if (existing)
                {
                    return 1;
                }

                Models.Category cat = new();

                cat.Name = request.CategoryName;
                cat.Description = request.CategoryDescription;
                cat.CreatedAtUtc = DateTime.UtcNow;

                await _context.Categories.AddAsync(cat);
                await _context.SaveChangesAsync();

                return 2;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public async Task<int> UpdateCategory(UpdateCategoryRequest req)
        {
            try
            {
                var existing = await _context.Categories.FirstOrDefaultAsync(x => x.Id == req.CategoryId);

                if (existing is null)
                {
                    return 1;
                }

                existing.Name = req.CategoryName;
                existing.Description = req.CategoryDescription;
                existing.UpdatedAtUtc = DateTime.UtcNow;

                _context.Categories.Update(existing);
                await _context.SaveChangesAsync();

                return 2;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task<int> DeleteCategory(int id)
        {
            try
            {
                var data = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);

                //_context.Categories.Remove(data);
                //await _context.SaveChangesAsync();

                data.IsDeleted = true;

                _context.Categories.Update(data);
                await _context.SaveChangesAsync();

                return 1;

            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
