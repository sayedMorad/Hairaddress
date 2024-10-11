using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Data.SqlClient;
using HairDresser.Classes;
using HairDresser.Models;
using HairDresser.Servieces;

namespace HairDresser.FRMs
{
    public partial class FrmPrucherAppLibary : Form
    {

        private readonly PurchaseService _service;
        private BindingList<PurchaseItem> _items = new BindingList<PurchaseItem>();
        private BindingSource _bsItems = new BindingSource();

        // ربط هذا السطر بالـ connection string الخاص بك
        private string ConnectionString = Connection.connection_string;

        public FrmPrucherAppLibary()
        {
            InitializeComponent();

            _service = new PurchaseService(ConnectionString);

            // إعداد البايندينج
            _bsItems.DataSource = _items;
            dGViewSales.AutoGenerateColumns = false;
            dGViewSales.DataSource = _bsItems;

            // تهيئة أعمدة العرض (يمكن عملها عبر Designer أيضاً)
            SetupGridColumns();

            // تهيئة combo boxes
            LoadLookups();

            // منع السطر الفارغ التلقائي
            dGViewSales.AllowUserToAddRows = false;

            // تعيين أحداث
            _items.ListChanged += Items_ListChanged;
        }

        private void SetupGridColumns()
        {
            dGViewSales.Columns.Clear();
            dGViewSales.RowHeadersWidth = 50;

            dGViewSales.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Barcode",
                HeaderText = "كود المنتج",
                Width = 140
            });

            dGViewSales.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Description",
                HeaderText = "وصف المنتج",
                Width = 150
            });

            dGViewSales.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "UnitName",
                HeaderText = "الوحدة",
                Width = 80
            });

            dGViewSales.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "TypeName",
                HeaderText = "نوع المنتج",
                Width = 80
            });

            dGViewSales.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Price",
                HeaderText = "الثمن",
                Width = 80,
                DefaultCellStyle = { Format = "N3" }
            });

            dGViewSales.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Quantity",
                HeaderText = "الكمية",
                Width = 80
            });

            dGViewSales.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Total",
                HeaderText = "الاجمالى",
                Width = 100,
                DefaultCellStyle = { Format = "N3" }
            });

            // Hidden technical columns
            dGViewSales.Columns.Add(new DataGridViewTextBoxColumn() { DataPropertyName = "ProductId", Visible = false });
            dGViewSales.Columns.Add(new DataGridViewTextBoxColumn() { DataPropertyName = "UnitId", Visible = false });
            dGViewSales.Columns.Add(new DataGridViewTextBoxColumn() { DataPropertyName = "TypeId", Visible = false });
        }

        private void LoadLookups()
        {
            try
            {
                var dtTypes = _service.GetPurchaseTypes();
                cbxTypePur.DisplayMember = "TypeName";
                cbxTypePur.ValueMember = "Id";
                cbxTypePur.DataSource = dtTypes;

                var dtUnits = _service.GetUnits();
                cbx_Uints.DisplayMember = "UnitName";
                cbx_Uints.ValueMember = "Id";
                cbx_Uints.DataSource = dtUnits;
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل البيانات: " + ex.Message);
            }
        }

        private void Items_ListChanged(object sender, ListChangedEventArgs e)
        {
            // إعادة حساب الإجماليات
            txtTotalG.Text = _items.Sum(x => x.Total).ToString("0.###");
            txtAountTotal.Text = txtTotalG.Text; // سيعدل لاحقاً بعد إدخال الضريبة
        }

        // زر جديد
        private void but_New_Click(object sender, EventArgs e)
        {
            btn_save.Enabled = true;
            but_New.Enabled = false;
            ClearForm();
            txtInvocNo.Focus();
        }

        private void ClearForm()
        {
            txtBarcode.Clear();
            txtDesc.Clear();
            txtprice.Clear();
            txtQunt.Clear();
            txtAmount.Clear();

            txtVonderName.Clear();
            txtTotalG.Clear();
            txtInvocNo.Clear();
            txtTax.Clear();
            txtAountTotal.Clear();

            _items.Clear();
        }

        // البحث عن المنتج بواسطة الباركود
        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            var barcode = txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(barcode)) return;

            var dt = _service.GetProductByBarcode(barcode);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("المنتج غير مسجل بقاعدة البيانات", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dt.Rows[0];
            txtDesc.Text = row["Name"].ToString();
            txtQunt.Text = "1";
            txtprice.Text = Convert.ToDecimal(row["Price"]).ToString("0.###");
            txtprice.Focus();

            // حفظ بيانات مؤقتة
            IdProdct = Convert.ToInt32(row["ProductId"]);
            txtBarcode.Text = row["Barcode"].ToString();
            cbx_Uints.SelectedValue = row["UnitId"];
            cbxTypePur.SelectedValue = row["TypeId"];
        }

        public int IdProdct { get; private set; }

        // حساب ومعالجة الإدخال
        private void txtprice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            CalculateAmount();
            txtQunt.Focus();
        }

        private void CalculateAmount()
        {
            if (decimal.TryParse(txtprice.Text, out decimal price) && decimal.TryParse(txtQunt.Text, out decimal qty))
            {
                txtAmount.Text = (Math.Round(price * qty, 3)).ToString("0.###");
            }
            else
            {
                txtAmount.Text = "0";
            }
        }

        // إضافة سطر إلى القائمة
        private void txtQunt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            CalculateAmount();

            if (!int.TryParse(IdProdct.ToString(), out int prodId) || prodId <= 0)
            {
                MessageBox.Show("المنتج غير محدد. اختر منتجاً أولاً.");
                return;
            }

            if (_items.Any(x => x.ProductId == prodId))
            {
                MessageBox.Show("هذا المنتج تم إدخاله مسبقاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                ClearProductInputs();
                return;
            }

            if (!decimal.TryParse(txtprice.Text, out decimal price) || !decimal.TryParse(txtQunt.Text, out decimal qty))
            {
                MessageBox.Show("الكمية أو السعر غير صالح");
                return;
            }

            var item = new PurchaseItem
            {
                ProductId = prodId,
                Barcode = txtBarcode.Text,
                Description = txtDesc.Text,
                Price = price,
                Quantity = qty,
                UnitId = Convert.ToInt32(cbx_Uints.SelectedValue ?? 0),
                UnitName = cbx_Uints.Text,
                TypeId = Convert.ToInt32(cbxTypePur.SelectedValue ?? 0),
                TypeName = cbxTypePur.Text
            };

            _items.Add(item);

            ClearProductInputs();
            txtBarcode.Focus();
        }

        private void ClearProductInputs()
        {
            txtBarcode.Clear();
            txtDesc.Clear();
            txtQunt.Clear();
            txtprice.Clear();
            txtAmount.Clear();
            cbxTypePur.SelectedIndex = 0;
            cbx_Uints.SelectedIndex = 0;
            IdProdct = 0;
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_items.Any())
                {
                    MessageBox.Show("لا توجد عناصر في الفاتورة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtInvocNo.Text))
                {
                    MessageBox.Show("يرجى إدخال رقم الفاتورة");
                    return;
                }

                if (!int.TryParse(User.CurrentUserID.ToString(), out int createdBy))
                {
                    MessageBox.Show("User context invalid");
                    return;
                }

                if (!decimal.TryParse(txtTax.Text, out decimal tax)) tax = 0m;
                if (!decimal.TryParse(txtAountTotal.Text, out decimal totalAmount)) totalAmount = _items.Sum(x => x.Total) + tax;

                var header = new PurchaseHeader
                {
                    InvoiceNo = txtInvocNo.Text.Trim(),
                    SupplierId = Convert.ToInt32(VonderID),
                    PurchaseDate = dateTimePicker1.Value.Date,
                    Tax = tax,
                    AmountTotal = totalAmount,
                    CreatedBy = createdBy
                };

                int newId = _service.AddPurchase(header, _items);

                MessageBox.Show("تم حفظ الفاتورة بنجاح. رقم الفاتورة: " + newId);

                but_New.Enabled = true;
                btn_save.Enabled = false;
                but_New.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // حذف سطر
        private void deleteTools_Click(object sender, EventArgs e)
        {
            if (dGViewSales.CurrentRow == null) return;
            var item = dGViewSales.CurrentRow.DataBoundItem as PurchaseItem;
            if (item != null) _items.Remove(item);
        }

        // اختيار المورد
        private int VonderID { get; set; }
        private Suppliers clsSuppliers = new Suppliers(); // افتراض وجود كلاس قديم لعرض الموردين

        private void btn_Select_Click(object sender, EventArgs e)
        {
            try
            {
                var frm = new FrmChooseData();
                frm.Text = "الموردين";
                frm.LoadData = clsSuppliers.GetAll();
                frm.ShowDialog();
                if (frm.Dgv_GetData.CurrentRow != null)
                {
                    VonderID = Convert.ToInt32(frm.Dgv_GetData.CurrentRow.Cells[0].Value);
                    txtVonderName.Text = frm.Dgv_GetData.CurrentRow.Cells[1].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // أحداث بسيطة للتحأكد من المدخلات الرقمية
        private void txtprice_KeyPress(object sender, KeyPressEventArgs e)
        {
            char sp = Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != sp)
                e.Handled = true;
        }

        private void txtQunt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
                e.Handled = true;
        }

        private void txtTax_Validating(object sender, CancelEventArgs e)
        {
            if (!decimal.TryParse(txtTax.Text, out decimal tax)) tax = 0m;
            if (!decimal.TryParse(txtTotalG.Text, out decimal amount)) amount = 0m;
            txtAountTotal.Text = (amount + tax).ToString("0.###");
        }
        private void btn_returnProd_Click(object sender, EventArgs e)
        {
            try
            {
                // فتح شاشة اختيار المنتجات (كما في الكود القديم)
                FrmChooseData frm = new FrmChooseData();
                frm.Text = "اختيار منتج";

                // جلب المنتجات من قاعدة البيانات عبر خدمة الشراء
                frm.LoadData = _service.GetAllProducts();   // ← نضيف دالة جديدة بالخدمة
                frm.ShowDialog();

                if (frm.Dgv_GetData.CurrentRow == null)
                    return;

                // قراءة البيانات المختارة
                IdProdct = Convert.ToInt32(frm.Dgv_GetData.CurrentRow.Cells[0].Value);
                txtDesc.Text = frm.Dgv_GetData.CurrentRow.Cells[1].Value.ToString();
                txtBarcode.Text = frm.Dgv_GetData.CurrentRow.Cells[2].Value.ToString();
                txtprice.Text = Convert.ToDecimal(frm.Dgv_GetData.CurrentRow.Cells[3].Value).ToString("0.###");

                // تعبئة ComboBoxes
                //cbx_Uints.SelectedValue = frm.Dgv_GetData.CurrentRow.Cells["UnitId"].Value;
                //cbxTypePur.SelectedValue = frm.Dgv_GetData.CurrentRow.Cells["TypeId"].Value;

                txtQunt.Text = "1";
                CalculateAmount();
                txtprice.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ: " + ex.Message);
            }
        }
        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        // Form Load
        private void FrmPrucherAppLibary_Load(object sender, EventArgs e)
        {
            txtInvocNo.Focus();
        }

    }
}