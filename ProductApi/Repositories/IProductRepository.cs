using ProductApi.DTOs;
using ProductApi.Models;

namespace ProductApi.Repositories;

public interface IProductRepository
{
    List<Product> GetAll(string? search, int page = 1, int pagesize = 5);

    Product? GetById(int id);
    void Add(Product product);
    void Update(Product product);
    void Delete(int id);
    bool Exists(int id);
    void Save();
    bool ExistsByNameAndCategory(string name, int categoryId);

}