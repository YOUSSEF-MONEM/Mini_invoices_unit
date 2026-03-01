using Invoices.Core.Entities;
using Invoices.Infrastructure.EntitiesConfigurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Invoices.Infrastructure
{
    public class InvoicesDbContext : DbContext
    {
        public InvoicesDbContext(DbContextOptions<InvoicesDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            new InvoiceConfigurations().Configure(modelBuilder.Entity<Invoice>());
            new InvoiceLineItemConfigurations().Configure(modelBuilder.Entity<InvoiceLineItem>());
        }

        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceLineItem> InvoiceLineItems { get; set; }

    }
}
