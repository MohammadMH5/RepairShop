using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairShop.Domain.Entities;

namespace RepairShop.Infrastructure.Persistence.Configurations;

public class RepairConfiguration : IEntityTypeConfiguration<Repair>
{
    public void Configure(EntityTypeBuilder<Repair> builder)
    {
        builder.ToTable("Repairs");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.DeviceType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.Brand)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.Model)
            .HasMaxLength(100);

        builder.Property(r => r.ProblemDescription)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(r => r.Notes)
            .HasMaxLength(1000);

        builder.Property(r => r.Status)
            .IsRequired()
            .HasConversion<int>();   // ذخیره به صورت عدد

        // هزینه‌ها: precision 18,2 یعنی ۱۸ رقم کل، ۲ رقم اعشار
        builder.Property(r => r.PartsCost)
            .HasColumnType("decimal(18,2)");

        builder.Property(r => r.LaborCost)
            .HasColumnType("decimal(18,2)");

        builder.Property(r => r.TotalCost)
            .HasColumnType("decimal(18,2)");

        // ایندکس برای گزارش‌گیری سریع بر اساس تاریخ
        builder.HasIndex(r => r.ReceivedDate);

        // رابطه یک-به-چند: Repair → RepairParts
        builder.HasMany(r => r.RepairParts)
            .WithOne(p => p.Repair)
            .HasForeignKey(p => p.RepairId)
            .OnDelete(DeleteBehavior.Cascade);   // اگه تعمیر حذف شد، قطعاتش هم پاک بشن
    }
}