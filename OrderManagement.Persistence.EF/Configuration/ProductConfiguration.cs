using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Aggregates.Product;

namespace OrderManagement.Persistence.EF.Configuration;

internal class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedNever();


        builder.Property(p => p.Name)
            .HasMaxLength(200)
            .IsRequired();


        builder.Property(p => p.Description)
            .HasMaxLength(1000);


        builder.Property(p => p.Stock)
            .IsRequired();


        builder.Property(p => p.IsActive)
            .IsRequired();


        builder.OwnsOne(p => p.Price, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("PriceAmount")
                .HasPrecision(18, 2)
                .IsRequired();


            money.Property(m => m.Currency)
                .HasColumnName("PriceCurrency")
                .IsRequired();
        });
    }
}