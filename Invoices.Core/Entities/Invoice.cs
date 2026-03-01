using Invoices.Core.EntityEnterface;
using Invoices.Core.Exceptions;
using System;
using System.Collections.Generic;

namespace Invoices.Core.Entities
{
    public class Invoice : IEntity
    {
        public int Id { get; private set; }
        public string InvoiceNumber { get; private set; }
        public DateTime InvoiceDate { get; private set; }
        public string CustomerName { get; private set; }
        public string CustomerAddress { get; private set; }
        public List<InvoiceLineItem> LineItems { get; private set; } = new List<InvoiceLineItem>();
        public decimal TotalAmount => CalculateTotalAmount();

        private Invoice() { }

        public static Invoice Create(string invoiceNumber, DateTime invoiceDate, string customerName, string customerAddress)
        {
            var invoice = new Invoice();
            invoice.SetInvoiceNumber(invoiceNumber);
            invoice.SetInvoiceDate(invoiceDate);
            invoice.SetCustomerName(customerName);
            invoice.SetCustomerAddress(customerAddress);
            return invoice;
        }

        public void Update(string invoiceNumber, DateTime invoiceDate, string customerName, string customerAddress)
        {
            SetInvoiceNumber(invoiceNumber);
            SetInvoiceDate(invoiceDate);
            SetCustomerName(customerName);
            SetCustomerAddress(customerAddress);
        }

        // Setter Methods
        private void SetInvoiceNumber(string invoiceNumber)
        {
            if (string.IsNullOrWhiteSpace(invoiceNumber))
                throw new DomainException("Invoice number cannot be empty.");

            if (invoiceNumber.Trim().Length > 20)
                throw new DomainException("Invoice number cannot exceed 20 characters.");

            InvoiceNumber = invoiceNumber.Trim();
        }

        private void SetInvoiceDate(DateTime invoiceDate)
        {
            if (invoiceDate == default)
                throw new DomainException("Invoice date is required.");

            InvoiceDate = invoiceDate;
        }

        private void SetCustomerName(string customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new DomainException("Customer name cannot be empty.");

            if (customerName.Trim().Length > 100)
                throw new DomainException("Customer name cannot exceed 100 characters.");

            CustomerName = customerName.Trim();
        }

        private void SetCustomerAddress(string customerAddress)
        {
            if (string.IsNullOrWhiteSpace(customerAddress))
                throw new DomainException("Customer address cannot be empty.");

            if (customerAddress.Trim().Length > 250)
                throw new DomainException("Customer address cannot exceed 250 characters.");

            CustomerAddress = customerAddress.Trim();
        }

        private decimal CalculateTotalAmount()
        {
            decimal total = 0;
            foreach (var item in LineItems)
                total += item.LineTotal;
            return total;
        }
    }
}