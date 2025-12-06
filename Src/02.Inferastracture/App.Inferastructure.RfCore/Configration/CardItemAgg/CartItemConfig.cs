using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CartItemConfig : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.HasKey(ci => ci.Id);

        builder.Property(ci => ci.Quantity)
               .IsRequired()
               .HasDefaultValue(1);
        builder.Property(ci => ci.AddedDate)
              .IsRequired();


        builder.HasOne(ci => ci.User)
             .WithMany(u => u.CartItems)
             .HasForeignKey(ci => ci.UserId)
             .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ci => ci.Product)
              .WithMany()
              .HasForeignKey(ci => ci.ProductId)
              .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ci => new { ci.UserId, ci.ProductId })
            .IsUnique(false); // اجازه می‌دهیم کاربر چندبار یک محصول رو اضافه کنه
    }
}

