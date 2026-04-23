using Microsoft.EntityFrameworkCore;
using MyApi.Data;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductDto>> GetAll()
    {
        return await _db.Products
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name ?? "",
                ImageUrl = p.ImageUrl ?? "",
                Stock = p.Stock,
                Price = p.Price
            })
            .ToListAsync();
    }

    public async Task<ProductDto?> GetById(int id)
    {
        return await _db.Products
            .Where(p => p.Id == id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name ?? "",
                ImageUrl = p.ImageUrl ?? "",
                Stock = p.Stock,
                Price = p.Price
            })
            .FirstOrDefaultAsync();
    }

   
    public async Task<bool> Delete(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p == null) return false;

        _db.Products.Remove(p);
        await _db.SaveChangesAsync();
        return true;
    }

}