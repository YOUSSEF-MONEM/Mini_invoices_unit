using Invoices.Core.EntityEnterface;
using Invoices.Core.Enums;
using Invoices.Core.Exceptions;
using System;

namespace Invoices.Core.Entities
{
    public class InvoiceLineItem : IEntity
    {
        public int Id { get; private set; }
        public string ItemCode { get; private set; }
        public string ItemName { get; private set; }
        public decimal Quantity { get; private set; }
        public UnitOfMeasurement UnitOfMeasure { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal LineTotal => Quantity * UnitPrice;
        public int InvoiceId { get; private set; }
        public Invoice Invoice { get; private set; }

        private InvoiceLineItem() { }

        public static InvoiceLineItem Create(string itemCode, string itemName, decimal quantity, UnitOfMeasurement unitOfMeasure, decimal unitPrice)
        {
            var item = new InvoiceLineItem();
            item.SetItemCode(itemCode);
            item.SetItemName(itemName);
            item.SetQuantity(quantity);
            item.SetUnitOfMeasure(unitOfMeasure);
            item.SetUnitPrice(unitPrice);
            return item;
        }

        public void Update(string itemCode, string itemName, decimal quantity, UnitOfMeasurement unitOfMeasure, decimal unitPrice)
        {
            SetItemCode(itemCode);
            SetItemName(itemName);
            SetQuantity(quantity);
            SetUnitOfMeasure(unitOfMeasure);
            SetUnitPrice(unitPrice);
        }

        // Setter Methods
        private void SetItemCode(string itemCode)
        {
            if (string.IsNullOrWhiteSpace(itemCode))
                throw new DomainException("Item code cannot be empty.");

            if (itemCode.Trim().Length > 20)
                throw new DomainException("Item code cannot exceed 20 characters.");

            ItemCode = itemCode.Trim();
        }

        private void SetItemName(string itemName)
        {
            if (string.IsNullOrWhiteSpace(itemName))
                throw new DomainException("Item name cannot be empty.");

            if (itemName.Trim().Length > 150)
                throw new DomainException("Item name cannot exceed 150 characters.");

            ItemName = itemName.Trim();
        }

        private void SetQuantity(decimal quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than zero.");

            Quantity = quantity;
        }

        private void SetUnitOfMeasure(UnitOfMeasurement unitOfMeasure)
        {
            if (!Enum.IsDefined(typeof(UnitOfMeasurement), unitOfMeasure))
                throw new DomainException("Invalid unit of measurement.");

            UnitOfMeasure = unitOfMeasure;
        }

        private void SetUnitPrice(decimal unitPrice)
        {
            if (unitPrice < 0)
                throw new DomainException("Unit price cannot be negative.");

            UnitPrice = unitPrice;
        }
    }
}
