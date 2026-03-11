using Microsoft.EntityFrameworkCore;
using RestaurantAPI.Data;
using RestaurantAPI.Models;
using RestaurantAPI.Services.Interfaces;

namespace RestaurantAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly RestaurantContext context;

        public ProductService(RestaurantContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            return await context.Set<Product>().ToListAsync();
        }

        public async Task<Product?> GetProductById(int id)
        {
            return await context.Set<Product>().FindAsync(id);
        }

        public async Task<Product> AddProduct(Product product)
        {
            context.Set<Product>().Add(product);
            await context.SaveChangesAsync();
            return product;
        }

        public async Task<Product?> UpdateProduct(int id, Product product)
        {
            var existing = await context.Set<Product>().FindAsync(id);

            if (existing == null)
                return null;

            existing.Name = product.Name;
            existing.Price = product.Price;

            await context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var product = await context.Set<Product>().FindAsync(id);

            if (product == null)
                return false;

            context.Set<Product>().Remove(product);
            await context.SaveChangesAsync();

            return true;
        }
    }
}