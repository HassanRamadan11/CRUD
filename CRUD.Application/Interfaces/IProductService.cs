using CRUD.Application.DTOs;

namespace CRUD.Application.Interfaces;

public interface IProductService
{
  Task<IEnumerable<ProductDto>> GetAll();
  Task<ProductDto?> GetById(Guid id);
  Task Create(ProductDto dto);
  Task Update(ProductDto dto);
  Task Delete(Guid id);
}