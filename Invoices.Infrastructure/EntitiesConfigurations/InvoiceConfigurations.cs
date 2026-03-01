using Invoices.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Invoices.Infrastructure.EntitiesConfigurations
{
    public class InvoiceConfigurations : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            // Table
            builder.ToTable("Invoices");

            // PK
            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.InvoiceNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.CustomerName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.CustomerAddress)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(x => x.InvoiceDate)
                .IsRequired();

            // TotalAmount is computed => ignore in DB
            builder.Ignore(x => x.TotalAmount);

            // Index على InvoiceNumber عشان unique وسريع في البحث
            builder.HasIndex(x => x.InvoiceNumber)
                .IsUnique()
                .HasDatabaseName("IX_Invoices_InvoiceNumber");
            // Index على CustomerName عشان البحث عن الفواتير حسب اسم العميل يكون أسرع
            builder.HasIndex(x => x.CustomerName)
                .HasDatabaseName("IX_Invoices_CustomerName");

            // Relationship
            builder.HasMany(x => x.LineItems)
                .WithOne(x => x.Invoice)
                .HasForeignKey(x => x.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
