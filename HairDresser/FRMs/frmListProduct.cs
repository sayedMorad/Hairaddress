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

//using MySql.Data.MySqlClient;
using System.Data.SqlClient;

namespace HairDresser.FRMs
{
    public partial class frmListProduct : Form
    {
        int productID;
        public SqlConnection LocalCon;
        public frmListProduct()
        {
            InitializeComponent();
            LocalCon = Classes.Connection.Connect();
        }
        //Classes.Connection clsConn = new Classes.Connection();
        public void LoadProducts(string strSearch)
        {
            try
            {
                SQLConn.sqL = "SELECT P_Id, P_NameProduct,P_Barcode, P_Price,Isnull(P_StockOnHand,0) as StocksOnHand , Cg_CategoriesName FROM Products as P LEFT JOIN Categories C ON P.P_CategoryID = C.Cg_ID WHERE P.P_NameProduct LIKE  @Description OR P.P_Barcode LIKE @Barcode OR P_Id like @ID  ORDER BY Cg_CategoriesName";
               // SQLConn.ConnDB();
               
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, LocalCon);
                SQLConn.cmd.Parameters.AddWithValue("@Description", "%" + strSearch + "%");
                SQLConn.cmd.Parameters.AddWithValue("@Barcode", "%" + strSearch + "%");
                SQLConn.cmd.Parameters.AddWithValue("@Id", "%" + strSearch + "%");
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                SQLConn.dr = SQLConn.cmd.ExecuteReader();

                ListViewItem x = null;
                ListView1.Items.Clear();


                while (SQLConn.dr.Read() == true)
                {
                    x = new ListViewItem(SQLConn.dr["P_Id"].ToString());
                    x.SubItems.Add(SQLConn.dr["P_NameProduct"].ToString());
                 //   x.SubItems.Add(SQLConn.dr["Description"].ToString());
                    x.SubItems.Add(SQLConn.dr["P_Barcode"].ToString());
                    x.SubItems.Add(SQLConn.dr["Cg_CategoriesName"].ToString());
                    x.SubItems.Add(Strings.Format(SQLConn.dr["P_Price"], "#,##0.00"));
                    x.SubItems.Add(Strings.Format(SQLConn.dr["StocksOnHand"],"#0"));
                    //x.SubItems.Add(SQLConn.dr["ReOrderLevel"].ToString());

                    ListView1.Items.Add(x);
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

        private void btnNew_Click(object sender, EventArgs e)
        {
            SQLConn.adding = true;
            SQLConn.updating = false;
            int init = 0;
            FrmAddEditProduct aeP = new FrmAddEditProduct(init);
            aeP.ShowDialog();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (ListView1.Items.Count == 0)
            {
                Interaction.MsgBox("Please select record to update", MsgBoxStyle.Exclamation, "Update");
                return;
            }
            try
            {
                if (string.IsNullOrEmpty(ListView1.FocusedItem.Text))
                {

                }
                else
                {
                    SQLConn.adding = false;
                    SQLConn.updating = true;
                    productID = Convert.ToInt32(ListView1.FocusedItem.Text);
                   
                    FrmAddEditProduct aeP = new FrmAddEditProduct(productID);
                   
                    aeP.ShowDialog();
                }
            }
            catch
            {
                Interaction.MsgBox("Please select record to update", MsgBoxStyle.Exclamation, "Update");
                return;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SQLConn.strSearch = Interaction.InputBox("ENTER PRODUCT NAME OR BARCODE.", "Search Product", " ");

            if (SQLConn.strSearch.Length >= 1)
            {
                LoadProducts(SQLConn.strSearch.Trim());
            }
            else if (string.IsNullOrEmpty(SQLConn.strSearch))
            {
                return;
            }
        }

        private void frmListProduct_Load(object sender, EventArgs e)
        {
            LoadProducts("");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void picClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnStocksIn_Click(object sender, EventArgs e)
        {
            if (ListView1.Items.Count == 0)
            {
                Interaction.MsgBox("Please select record to add stock", MsgBoxStyle.Exclamation, "StocksIn");
                return;
            }
            try
            {
                if (string.IsNullOrEmpty(ListView1.FocusedItem.Text))
                {

                }
                else
                {

                    productID = Convert.ToInt32(ListView1.FocusedItem.Text);
                    FRMs.FrmListProductStockIn aeP = new FrmListProductStockIn(productID);
                    aeP.ShowDialog();
                }
            }
            catch
            {
                Interaction.MsgBox("Please select record to add stock", MsgBoxStyle.Exclamation, "StocksIn");
                return;
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
           // frmImportProduct ip = new frmImportProduct();
            //ip.ShowDialog();
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ListView1.FocusedItem.Text))
                {

                }
                else
                {
                    if (MessageBox.Show("هل انت متاكد من انك تريد حذف هذه الخدمة أو المنتج؟", "تنبية",MessageBoxButtons.YesNo,MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        productID = Convert.ToInt32(ListView1.FocusedItem.Text);
                        Classes.Products clsProducts = new Classes.Products();
                        clsProducts.IDPro = productID;
                        if (clsProducts.Delete())
                        {
                            Interaction.MsgBox("Deleted Successful ...", MsgBoxStyle.Information, "Deleted info");
                            LoadProducts("");

                        }
                    }
                   
                }
            }
            catch
            {
                Interaction.MsgBox("Please select record to update", MsgBoxStyle.Exclamation, "Update");
                return;
            }
            
           
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
