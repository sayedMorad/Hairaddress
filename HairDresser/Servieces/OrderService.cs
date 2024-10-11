using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HairDresser.Classes;
using HairDresser.Models;

namespace HairDresser.Servieces
{
    public class OrderService
    {
        private readonly DataTable _invoiceTable;
        public int MaxServices { get; set; } = 5; // الحد الأقصى للخدمات
        private readonly VATService _vatService;

        public OrderService()
        {
            _invoiceTable = new DataTable();
            _invoiceTable.Columns.Add("ProductId");
            _invoiceTable.Columns.Add("Name");
            _invoiceTable.Columns.Add("Price", typeof(decimal));
            _invoiceTable.Columns.Add("Quantity", typeof(int));
            _invoiceTable.Columns.Add("Total", typeof(decimal));
        }
        public OrderService(VATService vatService)
        {
            _vatService = vatService;
        }
        public bool AddProductToInvoice(Products product, int quantity)
        {
            if (_invoiceTable.Rows.Count >= MaxServices)
                return false;

            var row = _invoiceTable.NewRow();
            //row["ProductId"] = product.Id;
            //row["Name"] = product.Name;
            row["Price"] = product.Price;
            row["Quantity"] = quantity;
            row["Total"] = product.Price * quantity;

            _invoiceTable.Rows.Add(row);
            return true;
        }

        public DataTable GetInvoiceTable()
        {
            return _invoiceTable;
        }
        
        public decimal CalculateVAT(decimal amount)
        {
            return _vatService.GetVATRate() * amount / 100;
        }

        public decimal CalculateTotal(OrderModel order)
        {
            return order.Items.Sum(item => item.Total);
        }

        public void AddItem(OrderModel order, OrderItemModel item)
        {
            var existingItem = order.Items.FirstOrDefault(i => i.ProductId == item.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                order.Items.Add(item);
            }
        }

        public void RemoveItem(OrderModel order, int productId)
        {
            var item = order.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                order.Items.Remove(item);
            }

        }
        public void ApplyDiscount(OrderModel order, decimal discount)
        {
            order.Discount = discount;
        }

        public void FinalizeOrder(OrderModel order)
        {
            order.VAT = CalculateVAT(order.TotalAmount);
           // order.NetAmount = order.TotalAmount - order.Discount + order.VAT;
        }


    }
}
