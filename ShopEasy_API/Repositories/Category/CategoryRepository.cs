using Azure;
using Microsoft.EntityFrameworkCore;
using ShopEasy_API.Data;
using ShopEasy_API.DTO;
using ShopEasy_API.Generics;
using ShopEasy_API.Models;

namespace ShopEasy_API.Repositories.Category
{
    public interface ICategoryRepository
    {
        Task<ResponseModel<object>> GetAllCategories();
        Task<ResponseModel<object>> GetCategoryById(int id);
        Task<ResponseModel<object>> CreateCategory(CreateCategoryRequest request);
        Task<ResponseModel<object>> UpdateCategory(UpdateCategoryRequest req);
        Task<ResponseModel<object>> DeleteCategory(int id);
    }

    public class CategoryRepository(AppDbContext _context) : ICategoryRepository
    {
        public async Task<ResponseModel<object>> GetAllCategories()
        {
            ResponseModel<object> response = new();
            var data = await _context.Categories.Where(x=> !x.IsDeleted).ToListAsync();

            if(data.Count > 0)
            {
                response.Status = true;
                response.Message = "Data Fetched Successfully";
                response.Data = data;
            }
            else
            {
                response.Message = "No Data Found";                
            }

            return response ;
        }

        public async Task<ResponseModel<object>> GetCategoryById(int id)
        {
            ResponseModel<object> response = new();

            var data = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if(data is null)
            {
                response.Message = "No Data Found";
            }
            else
            {
                response.Status = true;
                response.Data = data;
            }
            return response;
        }

        public async Task<ResponseModel<object>> CreateCategory(CreateCategoryRequest request)
        {
            ResponseModel<object> response = new();
            try
            {
                var existing = await _context.Categories.AnyAsync(x => x.Name == request.CategoryName);

                if (existing)
                {
                    response.Message = "Category Already Exists With Same Name";
                    return response;
                }

                Models.Category cat = new();

                cat.Name = request.CategoryName;
                cat.Description = request.CategoryDescription;
                cat.CreatedAtUtc = DateTime.UtcNow;

                await _context.Categories.AddAsync(cat);
                await _context.SaveChangesAsync();

                response.Message = "Category Saved Successfully";
                response.Status = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = "Something went wrong!";
                response.Status = false;
                response.StatusCode = 500;
                return response;
            }
        }

        public async Task<ResponseModel<object>> UpdateCategory(UpdateCategoryRequest req)
        {
            ResponseModel<object> response = new();
            try
            {
                var existing = await _context.Categories.FirstOrDefaultAsync(x => x.Id == req.CategoryId);

                if (existing is null)
                {
                    response.Message = "No Category Found!";
                    return response;
                }

                existing.Name = req.CategoryName;
                existing.Description = req.CategoryDescription;
                existing.UpdatedAtUtc = DateTime.UtcNow;

                _context.Categories.Update(existing);
                await _context.SaveChangesAsync();

                response.Message = "Category Updated Successfully";
                response.Status = true;
                return response;
            }
            catch (Exception)
            {
                response.Message = "Something went wrong!";
                response.Status = false;
                response.StatusCode = 500;
                return response;
            }
        }

        public async Task<ResponseModel<object>> DeleteCategory(int id)
        {
            ResponseModel<object> response = new();
            try
            {
                var data = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
                if (data is null)
                {
                    response.Message = "No Category Found!";
                    return response;
                }

                if (data.IsDeleted)
                {
                    response.Message = "Category Already Deleted";
                    return response;
                }

                //_context.Categories.Remove(data);
                //await _context.SaveChangesAsync();

                data.IsDeleted = true;

                _context.Categories.Update(data);
                await _context.SaveChangesAsync();

                response.Message = "Category Deleted Successfully";
                response.Status = true;
                return response;
            }
            catch (Exception)
            {
                response.Message = "Something went wrong!";
                response.Status = false;
                response.StatusCode = 500;
                return response;
            }
        }
    }
}
