using Microsoft.EntityFrameworkCore;
using ShopEasy_API.Data;
using ShopEasy_API.DTO;
using ShopEasy_API.Generics;
using ShopEasy_API.Models;
using ShopEasy_API.Services;

namespace ShopEasy_API.Repositories.Product
{
    public interface IProductRepository
    {
        Task<ResponseModel<object>> GetAllProducts();
        Task<ResponseModel<object>> GetProductById(int id);
        Task<ResponseModel<object>> CreateProduct(CreateProductRequest dto);
        Task<ResponseModel<object>> UpdateProduct(UpdateProductRequest dto);
        Task<ResponseModel<object>> DeleteProduct(int id);
    }
    public class ProductRepository(AppDbContext _context, IBlobStorageService blobStorageService) : IProductRepository
    {
        public async Task<ResponseModel<object>> GetAllProducts()
        {
            ResponseModel<object> response = new();
            var list = await _context.Products.Select(x => new { x.Id, x.CategoryId, x.Name, x.Description, x.Stock, x.Price, x.ImageUrl, x.IsDeleted }).AsNoTracking().Where(x => !x.IsDeleted).ToListAsync();

            response.Status = list.Count > 0;
            response.Message = list.Count > 0 ? "List Fetched Successfully" : "No Product Found";
            response.Data = list.Count > 0 ? list : null;
            return response;
        }

        public async Task<ResponseModel<object>> GetProductById(int id)
        {
            ResponseModel<object> response = new();
            var list = await _context.Products.Select(x => new { x.Id, x.CategoryId, x.Name, x.Description, x.Stock, x.Price, x.ImageUrl, x.IsDeleted }).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            response.Status = list != null;
            response.Message = list == null ? "No Product Found" : "Product Fetched Suuccessfully!";
            response.Data = list == null ? null : list;
            return response;
        }

        public async Task<ResponseModel<object>> CreateProduct(CreateProductRequest dto)
        {
            ResponseModel<object> response = new();
            try
            {
                var existing = await _context.Products.Where(x => x.Name == dto.Name && x.CategoryId == dto.CategoryId).AnyAsync();

                if (existing)
                {
                    response.Message = "Product Already found in this category, Please Change the product name";
                    response.StatusCode = 200;
                    return response;
                }

                if (dto.ImageFiles.Count == 0)
                {
                    response.Message = "Please Upload Product Images";
                    response.StatusCode = 200;
                    return response;
                }

                var product = new Models.Product
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    Stock = dto.Stock,
                    CategoryId = dto.CategoryId,
                    Price = dto.Price,
                };

                var transaction = _context.Database.BeginTransaction();
                try
                {
                    var entity = _context.Products.Add(product);
                    await _context.SaveChangesAsync();

                    foreach (var item in dto.ImageFiles)
                    {
                        var filename = await blobStorageService.UploadImageFile(item);

                        ProductImage img = new();

                        img.ProductId = entity.Entity.Id;
                        img.ImageName = filename; ;

                        _context.ProductImages.Add(img);
                        await _context.SaveChangesAsync();
                    }

                    transaction.Commit();
                    response.Message = "Product Created Successfully";
                    response.Status = true;
                    return response;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }               

            }
            catch (Exception ex)
            {
                response.Message = "Something Went Wrong";
                response.StatusCode = 500;
                return response;
            }
        }


        public async Task<ResponseModel<object>> UpdateProduct(UpdateProductRequest dto)
        {
            ResponseModel<object> response = new();
            try
            {
                var existing = await _context.Products.FirstOrDefaultAsync(x => x.Id == dto.ProductId);

                if (existing is null)
                {
                    response.Message = "Product is not exists.";
                    response.StatusCode = 200;
                    return response;
                }

                existing.Name = dto.Name;
                existing.Description = dto.Description;
                existing.Stock = dto.Stock;
                existing.CategoryId = dto.CategoryId;
                existing.Price = dto.Price;

                _context.Products.Update(existing);
                await _context.SaveChangesAsync();

                response.Message = "Product Update Successfully";
                response.Status = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = "Something Went Wrong";
                response.StatusCode = 500;
                return response;
            }
        }


        public async Task<ResponseModel<object>> DeleteProduct(int id)
        {
            ResponseModel<object> response = new();

            try
            {
                var existing = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);

                if (existing is null)
                {
                    response.Message = "Product is not exists.";
                    response.StatusCode = 200;
                    return response;
                }

                if (existing.IsDeleted)
                {
                    response.Message = "Product is already deleted.";
                    response.StatusCode = 200;
                    return response;
                }

                existing.IsDeleted = true;

                _context.Products.Update(existing);
                await _context.SaveChangesAsync();

                response.Message = "Product is Deleted Successfully";
                response.Status = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = "Something Went Wrong";
                response.StatusCode = 500;
                return response;
            }
        }
    }
}
