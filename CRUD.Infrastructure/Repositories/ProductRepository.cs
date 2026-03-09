using CRUD.Domain.Entities;
using CRUD.Domain.Interfaces;
using CRUD.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
  private readonly AppDbContext _context;

  public ProductRepository(AppDbContext context)
  {
    _context = context;
  }

  public async Task<IEnumerable<Product>> GetAllAsync()
      => await _context.Products.ToListAsync();

  public async Task<Product?> GetByIdAsync(Guid id)
      => await _context.Products.FindAsync(id);

  public async Task AddAsync(Product product)
  {
    _context.Products.Add(product);
    await _context.SaveChangesAsync();
  }

  public async Task UpdateAsync(Product product)
  {
    _context.Products.Update(product);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(Guid id)
  {
    var entity = await _context.Products.FindAsync(id);

    if (entity != null)
    {
      _context.Products.Remove(entity);
      await _context.SaveChangesAsync();
    }
  }
}