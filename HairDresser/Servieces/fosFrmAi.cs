using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HairDresser.Servieces
{
    
   
        public partial class fosFrmAi : Form
        {
            private readonly OrderService _orderService;
            private readonly ProductService _productService;
            private readonly CustomerService _customerService;
            private readonly VatService _vatService;

            private DataTable _invoiceTable;
            private decimal _totalAmount;

            public fosFrmAi()
            {
                InitializeComponent();
                _orderService = new OrderService();
                _productService = new ProductService();
                _customerService = new CustomerService();
                _vatService = new VatService();

                InitializeInvoiceTable();
                LoadCategories();
            }

            private void InitializeInvoiceTable()
            {
                _invoiceTable = new DataTable();
                _invoiceTable.Columns.Add("Barcode");
                _invoiceTable.Columns.Add("Name");
                _invoiceTable.Columns.Add("Price", typeof(decimal));
                _invoiceTable.Columns.Add("Quantity", typeof(int));
                _invoiceTable.Columns.Add("Total", typeof(decimal));
                DGV_Products.DataSource = _invoiceTable;
            }

            private void LoadCategories()
            {
                var categories = _productService.GetCategories();
                foreach (var category in categories)
                {
                    var button = new Button
                    {
                        Text = category.Name,
                        Size = new Size(100, 50),
                        Tag = category.Id
                    };
                    button.Click += CategoryButton_Click;
                    flowLPnlGategry.Controls.Add(button);
                }
            }

            private void CategoryButton_Click(object sender, EventArgs e)
            {
                var button = sender as Button;
                if (button == null) return;

                int categoryId = (int)button.Tag;
                LoadProducts(categoryId);
            }

            private void LoadProducts(int categoryId)
            {
                flowLayoutPanel1.Controls.Clear();
                var products = _productService.GetProductsByCategory(categoryId);
                foreach (var product in products)
                {
                    var button = new Button
                    {
                        Text = $"{product.Name} - {product.Price:C}",
                        Size = new Size(100, 50),
                        Tag = product
                    };
                    button.Click += ProductButton_Click;
                    flowLayoutPanel1.Controls.Add(button);
                }
            }

            private void ProductButton_Click(object sender, EventArgs e)
            {
                var button = sender as Button;
                if (button == null) return;

                var product = button.Tag as Product;
                if (product == null) return;

                AddProductToInvoice(product);
            }

            private void AddProductToInvoice(Product product)
            {
                var existingRow = _invoiceTable.AsEnumerable()
                    .FirstOrDefault(row => row.Field<string>("Barcode") == product.Barcode);

                if (existingRow != null)
                {
                    int quantity = existingRow.Field<int>("Quantity") + 1;
                    existingRow.SetField("Quantity", quantity);
                    existingRow.SetField("Total", quantity * product.Price);
                }
                else
                {
                    _invoiceTable.Rows.Add(product.Barcode, product.Name, product.Price, 1, product.Price);
                }

                UpdateTotalAmount();
            }

            private void UpdateTotalAmount()
            {
                _totalAmount = _invoiceTable.AsEnumerable()
                    .Sum(row => row.Field<decimal>("Total"));

                lblTotalAmount.Text = _totalAmount.ToString("C", CultureInfo.CurrentCulture);
            }

            private void btnSave_Click(object sender, EventArgs e)
            {
                if (_invoiceTable.Rows.Count == 0)
                {
                    MessageBox.Show("Please add products to the invoice.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var order = new Order
                {
                    CustomerId = GetSelectedCustomerId(),
                    TotalAmount = _totalAmount,
                    VatAmount = _vatService.CalculateVat(_totalAmount),
                    Items = _invoiceTable.AsEnumerable().Select(row => new OrderItem
                    {
                        ProductId = _productService.GetProductIdByBarcode(row.Field<string>("Barcode")),
                        Quantity = row.Field<int>("Quantity"),
                        Price = row.Field<decimal>("Price")
                    }).ToList()
                };

                _orderService.SaveOrder(order);
                MessageBox.Show("Order saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInvoice();
            }

            private int GetSelectedCustomerId()
            {
                // Logic to get selected customer ID
                return 0;
            }

            private void ClearInvoice()
            {
                _invoiceTable.Clear();
                UpdateTotalAmount();
            }
        }
    
}
