public interface IProductService
{
    Task<List<ProductDto>> GetAll();
    Task<ProductDto?> GetById(int id);
    Task<bool> Delete(int id);
}

