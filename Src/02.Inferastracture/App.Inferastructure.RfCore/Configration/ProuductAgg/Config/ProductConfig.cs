using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ProductConfig : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
               .IsRequired()
               .HasMaxLength(200);
        builder.Property(p => p.Price)
           .IsRequired();
        builder.Property(p => p.Stock)
               .IsRequired();

        builder.HasOne(p => p.Category)
           .WithMany(c => c.Products)
           .HasForeignKey(p => p.CategoryId)
           .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.Name);//همین ی دونه برا تست فایده اش چیه؟ افزایش بهره وری دیتا بیس
        builder.HasIndex(p => p.CategoryId);
    }
}
