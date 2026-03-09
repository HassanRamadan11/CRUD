using CRUD.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRUD.Infrastructure.EntityConfigurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
  public void Configure(EntityTypeBuilder<Product> builder)
  {

    builder.HasKey(p => p.Id);

    builder.Property(p => p.Name)
           .IsRequired()
           .HasMaxLength(200);

    builder.Property(p => p.Price)
           .IsRequired();
  }
}
