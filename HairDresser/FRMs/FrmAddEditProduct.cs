using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Linq;
using System.Xml.Linq;
using HairDresser.Classes;

//using MySql.Data.MySqlClient;
using System.Data.SqlClient;
using Zen.Barcode;
using System.Threading;

namespace HairDresser.FRMs
{
    public partial class FrmAddEditProduct : Form
    {
        int productID;
        int categoryID;
        bool ForSales = false;

        public SqlConnection LocalCon;
        
        public FrmAddEditProduct(int prodID)
        {
            Thread.CurrentThread.CurrentUICulture
               = new System.Globalization.CultureInfo(Properties.Settings.Default.Lang);

            InitializeComponent();
            productID = prodID;
            LocalCon = Classes.Connection.Connect();
        }

        private void GetProductNo()
        {
            try
            {
                SQLConn.sqL = "SELECT P_ID FROM Products ORDER BY P_Id DESC";
               // SQLConn.ConnDB();
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, LocalCon);
                SQLConn.dr = SQLConn.cmd.ExecuteReader();

                if (SQLConn.dr.Read() == true)
                {
                    lblProductNo.Text = (Convert.ToInt32(SQLConn.dr["P_Id"]) + 1).ToString();
                }
                else
                {
                    lblProductNo.Text = "1";
                }
            }
            catch (Exception ex)
            {
                Interaction.MsgBox(ex.ToString());
            }
            finally
            {
                
                SQLConn.cmd.Dispose();
                SQLConn.conn.Close();
                SQLConn.dr.Close();
            }
        }


        private void LoadUpdateCategory()
        {
            try
            {
                if (LocalCon.State == ConnectionState.Closed)
                {
                    LocalCon.Open();
                }
                SQLConn.sqL = "SELECT P_Id, P_NameProduct, P_Barcode, P.P_CategoryID, Cg_CategoriesName, P_Price,ForSales FROM Products as P LEFT JOIN Categories as C ON P.P_CategoryID = C.Cg_ID WHERE P_Id = '" + productID + "'";
               // SQLConn.ConnDB();
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, LocalCon);
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                SQLConn.dr = SQLConn.cmd.ExecuteReader();

                if (SQLConn.dr.Read() == true)
                {
                    lblProductNo.Text = SQLConn.dr["P_Id"].ToString();
                  //  txtProductCode.Text = SQLConn.dr["ProductCode"].ToString();
                    txtDescription.Text = SQLConn.dr["P_NameProduct"].ToString();
                    txtBarcode.Text = SQLConn.dr["P_Barcode"].ToString();
                    txtCategory.Text = SQLConn.dr["Cg_CategoriesName"].ToString();
                    txtCategory.Tag = SQLConn.dr["P_CategoryID"];
                    int _cat;
                    int.TryParse(SQLConn.dr["P_CategoryID"].ToString(), out _cat);
                    CategoryID = _cat;
                    ForSales = SQLConn.dr["ForSales"] != DBNull.Value
            && Convert.ToBoolean(SQLConn.dr["ForSales"]);
                    foreach (BoolItem item in comboForsales.Items)
                    {
                        if (item.Value == ForSales)
                        {
                            comboForsales.SelectedItem = item;
                            break;
                        }
                    }

                    txtUnitPrice.Text = Strings.Format(SQLConn.dr["P_Price"], "#,##0.000");
                   // txtStocksOnHand.Text = SQLConn.dr["StocksOnHand"].ToString();
                    //txtReorderLevel.Text = SQLConn.dr["ReorderLevel"].ToString();
                }
                SQLConn.dr.Close();
            }
            catch (Exception ex)
            {
                Interaction.MsgBox(ex.ToString());
            }
            finally
            {
                SQLConn.cmd.Dispose();
                SQLConn.conn.Close();
                SQLConn.dr.Close();
            }
        }


        private void AddProducts()
        {
            string barcode = "";

            if (txtBarcode.Text.Trim() == "")
            {
                barcode = "NO BARCODE";
            }
            else
            {
                barcode = txtBarcode.Text;
            }

            try
            {
                SQLConn.sqL = "INSERT INTO Products(P_Id, P_NameProduct, P_Barcode,  P_CategoryID, P_Price,P_CreateBy,P_CreateDate,forSales) "
                    + "VALUES('" + lblProductNo.Text + "', N'" + txtDescription.Text + "', '" + barcode + "', '" + categoryID + "',@Price,@user,GetDate(),"+ (ForSales ? 1 : 0) + ")";
                //SQLConn.ConnDB();
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, LocalCon);
                decimal PriceUnit;
                decimal.TryParse(txtUnitPrice.Text, out PriceUnit);
                SQLConn.cmd.Parameters.AddWithValue("@Price",PriceUnit);
                SQLConn.cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                SQLConn.cmd.ExecuteNonQuery();
                Interaction.MsgBox("Product successfully added.", MsgBoxStyle.Information, "Add Product");
               // AddStockIn();
            }
            catch (Exception ex)
            {
                Interaction.MsgBox(ex.Message);
            }
            finally
            {
                SQLConn.cmd.Dispose();
                //SQLConn.conn.Close();
            }
        }

        private void AddStockIn()
        {
            try
            {
                using (SqlConnection con = Connection.ConnectWithoutOpen())
                {
                    con.Open();
                    SQLConn.sqL = "INSERT INTO StockIn(ProductNo, Quantity, DateIn,Cg_CreateBy,Cg_CreateDate,St_PriceIn) Values('" + lblProductNo.Text + "', '" + txtStocksOnHand.Text + "', @date,@user,GETDATE(),@Price)";
                    SQLConn.cmd = new SqlCommand(SQLConn.sqL, con);
                    SQLConn.cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                    SQLConn.cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(DateTime.Now.ToShortDateString()));
                    decimal priceUnit;
                    decimal.TryParse(txtUnitPrice.Text, out priceUnit);
                    SQLConn.cmd.Parameters.AddWithValue("@Price", priceUnit);                   
                    SQLConn.cmd.ExecuteNonQuery();
                }                
            }
            catch (Exception ex)
            {
                Interaction.MsgBox(ex.ToString());
                MessageBox.Show(ex.Message);
            }
            finally
            {
                SQLConn.cmd.Dispose();
                //SQLConn.conn.Close();
            }
        }

        private void UpdateProduct()
        {
            try
            {
                SQLConn.sqL = @"UPDATE Products SET
                            P_NameProduct = @Name,
                            P_Barcode = @Barcode,
                            P_Price = @Price,
                            P_CategoryID = @CategoryID,
                            ForSales = @ForSales
                        WHERE P_Id = @ProductID";
                //SQLConn.sqL = $"UPDATE Products SET P_NameProduct = N'" + txtDescription.Text +  "', P_Barcode = '" + txtBarcode.Text.Trim() + 
                //    "', P_Price = '" + txtUnitPrice.Text.Replace(",", "") + /*"', StocksOnHand = '" + txtStocksOnHand.Text.Replace(",", "") + "', ReorderLevel = '" + txtReorderLevel.Text +*/ 
                //    "', P_CategoryID ='" + categoryID + "', ForSales = " + ForSales + "   WHERE P_Id = '" + productID + "'";
                //SQLConn.ConnDB();
                //  SQLConn.cmd = new SqlCommand(SQLConn.sqL, LocalCon);

                using (SqlCommand cmd = new SqlCommand(SQLConn.sqL, LocalCon))
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.Parameters.AddWithValue("@Name", txtDescription.Text);
                    cmd.Parameters.AddWithValue("@Barcode", txtBarcode.Text.Trim());
                    cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtUnitPrice.Text.Replace(",", "")));
                    cmd.Parameters.AddWithValue("@CategoryID", categoryID);
                    cmd.Parameters.AddWithValue("@ForSales", ForSales); // bool يعمل مباشرة مع BIT
                    cmd.Parameters.AddWithValue("@ProductID", productID);

                    cmd.ExecuteNonQuery();
                }
                //SQLConn.cmd.ExecuteNonQuery();

                Interaction.MsgBox("Product successfully Updated.", MsgBoxStyle.Information, "Update Product");
            }
            catch (Exception ex)
            {
                Interaction.MsgBox(ex.ToString());
            }
            finally
            {
                SQLConn.cmd.Dispose();
                SQLConn.conn.Close();
            }
        }

        private void ClearFields()
        {
            lblProductNo.Text = "";
            
            txtDescription.Text = "";
            txtBarcode.Text = "";
            txtCategory.Text = "";
            txtUnitPrice.Text = "";
            txtStocksOnHand.Text = "";
            txtReorderLevel.Text = "";
        }

        private void frmAddEditProduct_Load(object sender, EventArgs e)
        {
            comboForsales.DataSource = null;
            comboForsales.Items.Clear();

            comboForsales.Items.Add(new BoolItem { Value = true, Text = "نعم" });
            comboForsales.Items.Add(new BoolItem { Value = false, Text = "لا" });
            comboForsales.DropDownStyle = ComboBoxStyle.DropDownList;



            if (SQLConn.adding == true)
            {
                lblTitle.Text = "Adding New Product";
                ClearFields();
                GetProductNo();
            }
            else
            {
                lblTitle.Text = "Updating Product";
                Label8.Visible = false;
                txtStocksOnHand.Visible = false;
                LoadUpdateCategory();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtCategory.Text == "")
            {
                Interaction.MsgBox("Please select category.", MsgBoxStyle.Information, "Category");
                return;
            }

            if (SQLConn.adding == true)
            {
                AddProducts();
                if (CategoryID == 20)
                {
                    AddStockIn();
                    int _proId, _stock;
                    int.TryParse(lblProductNo.Text, out _proId);
                    int.TryParse(txtStocksOnHand.Text, out _stock);
                    clsProduct.IDPro = _proId;
                    clsProduct.Qty = _stock;
                    //clsProduct.AddTableStock();


                }
            }
            else
            {
                UpdateProduct();

            }

            if (System.Windows.Forms.Application.OpenForms["frmListProduct"] != null)
            {
                (System.Windows.Forms.Application.OpenForms["frmListProduct"] as frmListProduct).LoadProducts("");
            }

            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            FrmSelectCategory flc = new FrmSelectCategory(this, false);
            flc.ShowDialog();
            int CtgryId;
            int.TryParse(flc.ListView1.SelectedItems[0].Text, out CtgryId);
            if (CtgryId == 20)
            {

            }
           
        }

        public string Category
        {
            get { return txtCategory.Text; }
            set { txtCategory.Text = value; }
        }

        public int CategoryID
        {
            get { return categoryID; }
            set { categoryID = value; }
        }

       

        private void txtUnitPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            char sp = Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            if (!char.IsDigit(e.KeyChar) && e.KeyChar!=(char)8 && e.KeyChar!=sp)
            {
                e.Handled = true;
            }
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtBarcode.Text!= string.Empty)
                {
                    Button3.Focus();
                }
            }

        }
        Classes.Products clsProduct = new Classes.Products();
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                int IdCat;

                IdCat = clsProduct.GetMaxID();
                //IdCat = Convert.ToInt32(cmbCat.SelectedValue);
                //int MaxidP = Cls.Get_MaxIdProudect();
                string MaxidpZero = String.Format("{0:D3}", IdCat);

                string value = String.Format("{0:D3}", IdCat);
                Random rodm = new Random();
                int randoml = rodm.Next(0, 99999);
                //Int32.TryParse("Internal", out Ial);
                string barcodeNo;
                barcodeNo = value + randoml + MaxidpZero;
                txtBarcode.Text = barcodeNo;
                drawBarcode(barcodeNo);
                btnPrintBarcode.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void drawBarcode(string barcodeNo)
        {
            Pen penWideBlack = new Pen(Color.Black, 6);
            Brush brushBlack = Brushes.Black;
            Font fontsm = new Font("Arial", 10);
            Image barimg;
            Code128BarcodeDraw barcode = BarcodeDrawFactory.Code128WithChecksum;
            barimg = barcode.Draw(barcodeNo, 30);

            penWideBlack.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            penWideBlack.DashCap = System.Drawing.Drawing2D.DashCap.Round;
            pictureBox1.Image = barimg;

        }

        private void btnPrintBarcode_Click(object sender, EventArgs e)
        {
            printDialog1.AllowSomePages = true;
            printDialog1.ShowHelp = true;
            DialogResult result = printDialog1.ShowDialog();
            printDialog1.Document = printDocument1;
            if (result == DialogResult.OK)
            {
                printDocument1.Print();
            }
            
        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics graphics = e.Graphics;

            Font regular = new Font(FontFamily.GenericSansSerif, 10.0f, FontStyle.Regular);
            Font bold = new Font(FontFamily.GenericSansSerif, 10.0f, FontStyle.Bold);
            Font bold2 = new Font(FontFamily.GenericSansSerif, 12.0f, FontStyle.Bold);
            Font reglr2 = new Font(FontFamily.GenericSansSerif, 7.5f, FontStyle.Regular);
            Font reglrFooter = new Font(FontFamily.GenericSansSerif, 10.0f, FontStyle.Regular);
            float[] dashvalue = { 5, 2, 5, 2 };
            Pen pendash = new Pen(Color.Gainsboro, 1);
            pendash.DashPattern = dashvalue;
            //print header
            graphics.DrawString("وردة الصباح للحناء والتجميل", bold2, Brushes.Black, 50, 10);
            graphics.DrawString("سلطنة عمان - ولاية البريمى ", regular, Brushes.Black, 70, 30);
            //graphics.DrawString("TEL : 968 - ", regular, Brushes.Black, 120, 50);
            graphics.DrawLine(Pens.Black, 25, 70, 250, 70);


            // invoice Data

            Image i = pictureBox1.Image;
            int Hig = i.Height;
            graphics.DrawImage(i, 80, 80, i.Width, Hig + 20);

            graphics.DrawString(txtDescription.Text, regular, Brushes.Black, 80, Hig + 105);
            //graphics.DrawLine(Pens.Black, 10, Hig + 120, 320, Hig+120);


            //print footer
            //...
            // graphics.DrawLine(Pens.Black, 10,Hig+130, 320,Hig+130);



            graphics.DrawLine(pendash, new Point(10, Hig + 150), new Point(320, Hig + 150));
            graphics.DrawString("حيث يلتقى الإبداع مع الجمال ", reglrFooter, Brushes.Gray, 90, Hig + 170);
            //graphics.DrawString("إذا فقدت هذه الفاتورة ستفقد الخدمة", reglrFooter, Brushes.Black, 70, 125);
            //graphics.DrawString("عند عدم استخدام الفاتورة يجب ان تكون مختومة ", reglrFooter, Brushes.Black, 50,  140);
            //graphics.DrawString("المبلغ المدفوع غير مسترجع ", reglrFooter, Brushes.Gray, 90,  155);
            graphics.DrawLine(pendash, new Point(10, Hig + 190), new Point(320, Hig + 190));

            graphics.DrawString("Designe By Abna-mattar.com", reglr2, Brushes.Gray, 10, Hig + 200);


            regular.Dispose();
            bold.Dispose();
            bold2.Dispose();
            reglr2.Dispose();

            // Check to see if more pages are to be printed.
            //e.HasMorePages = (itemList.Count > 20);
        }

        private void comboForsales_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (comboForsales.SelectedItem is BoolItem item)
            {
                ForSales = item.Value;
            }
        }
    }
}
