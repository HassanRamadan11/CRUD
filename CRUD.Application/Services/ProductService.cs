using CRUD.Application.DTOs;
using CRUD.Application.Interfaces;
using CRUD.Domain.Entities;
using CRUD.Domain.Interfaces;

namespace CRUD.Application.Services;


public class ProductService : IProductService
{
  private readonly IProductRepository _repo;

  public ProductService(IProductRepository repo)
  {
    _repo = repo;
  }

  public async Task<IEnumerable<ProductDto>> GetAll()
  {
    var products = await _repo.GetAllAsync();

    return products.Select(x => new ProductDto
    {
      Id = x.Id,
      Name = x.Name,
      Price = x.Price
    });
  }

  public async Task<ProductDto?> GetById(Guid id)
  {
    var p = await _repo.GetByIdAsync(id);

    if (p == null) return null;

    return new ProductDto
    {
      Id = p.Id,
      Name = p.Name,
      Price = p.Price
    };
  }

  public async Task Create(ProductDto dto)
  {
    var product = new Product
    {
      Id = Guid.NewGuid(),
      Name = dto.Name,
      Price = dto.Price
    };

    await _repo.AddAsync(product);
  }

  public async Task Update(ProductDto dto)
  {
    var product = new Product
    {
      Id = dto.Id,
      Name = dto.Name,
      Price = dto.Price
    };

    await _repo.UpdateAsync(product);
  }

  public async Task Delete(Guid id)
  {
    await _repo.DeleteAsync(id);
  }
}
