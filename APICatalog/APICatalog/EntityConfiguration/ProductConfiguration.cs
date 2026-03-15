using APICatalog.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APICatalog.EntityConfiguration;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(150);
        builder.Property(p => p.Image).HasMaxLength(100);
        builder.Property(p => p.Price).HasPrecision(14,2);

        builder.HasOne<Category>(c => c.Category)
               .WithMany(p => p.Products)
               .HasForeignKey(p => p.CategoryId);
    }
}
