using asp.netcorewithangular.Data;
using asp.netcorewithangular.Model;
using Microsoft.EntityFrameworkCore;

namespace asp.netcorewithangular.Repository
{
    public class ProductRepositorycs
    {
        private readonly AppDbContext db;

        public ProductRepositorycs(AppDbContext dbContext)
        {
            this.db = dbContext;
        }

        public async Task<List<Product>> getAllProduct()
        {
            return await db.Products.ToListAsync();
        }

        public async Task SaveProduct(Product vm)
        {
            await db.Products.AddAsync(vm);
            await db.SaveChangesAsync();
        }

        public async Task updateProduct(int id, Product obj)
        { 
            var product = await db.Products.FindAsync(id); 
            if (product== null) 
            { 
                new Exception("Product not found."); 
            } 
            product.ProductName = obj.ProductName;
            product.productprice = obj.productprice;
            product.Description = obj.Description;
            product.Rating = obj.Rating;
            product.status = obj.status;

            await db.SaveChangesAsync(); 
        }

        public async Task deleteProduct(int id) 
        { 
            var product = await db.Products.FindAsync(id);
            if (product == null) 
            { 
                throw new Exception("Product not found.");
            } 
            db.Products.Remove(product);
            await db.SaveChangesAsync(); 
        }
    }
}
