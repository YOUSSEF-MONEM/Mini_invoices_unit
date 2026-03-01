using Invoices.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Invoices.Infrastructure.EntitiesConfigurations
{
    public class InvoiceLineItemConfigurations : IEntityTypeConfiguration<InvoiceLineItem>
    {
        public void Configure(EntityTypeBuilder<InvoiceLineItem> builder)
        {
            // Table
            builder.ToTable("InvoiceLineItems");

            // PK
            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.ItemCode)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.ItemName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Quantity)
                .IsRequired()
                .HasColumnType("decimal(18,3)"); // 3 decimals عشان الكميات ممكن تكون كسور

            builder.Property(x => x.UnitPrice)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.UnitOfMeasure)
                .IsRequired()
                .HasConversion<string>() // يحفظ اسم الـ enum مش الرقم
                .HasMaxLength(20);

            // LineTotal is computed => ignore in DB
            builder.Ignore(x => x.LineTotal);

            // Index على InvoiceId عشان الـ queries بتاعة invoice items تبقى سريعة
            builder.HasIndex(x => x.InvoiceId)
                .HasDatabaseName("IX_InvoiceLineItems_InvoiceId");

            // Index مركب لو محتاج تبحث بـ ItemCode جوا invoice معين
            builder.HasIndex(x => new { x.InvoiceId, x.ItemCode })
                .HasDatabaseName("IX_InvoiceLineItems_InvoiceId_ItemCode");
        }
    }
}