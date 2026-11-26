using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairShop.Domain.Entities;

namespace RepairShop.Infrastructure.Persistence.Configurations;

public class RepairPartConfiguration : IEntityTypeConfiguration<RepairPart>
{
    public void Configure(EntityTypeBuilder<RepairPart> builder)
    {
        builder.ToTable("RepairParts");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.PartName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Quantity)
            .IsRequired();

        builder.Property(p => p.UnitPrice)
            .HasColumnType("decimal(18,2)");

        // TotalPrice محاسباتی‌ست — در DB ذخیره نمی‌شه
        builder.Ignore(p => p.TotalPrice);
    }
}