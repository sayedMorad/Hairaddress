using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
//using MySql.Data.MySqlClient;
using Microsoft.VisualBasic;
using System.Data.SqlClient;
using HairDresser.Classes;

namespace HairDresser.FRMs
{
    public partial class FrmAddProductQuick : Form
    {
        int categoryID;
        //  frmPOS POS;
        public FrmAddProductQuick(Form callingForm)
        {
            InitializeComponent();
            //    POS = callingForm as frmPOS;
        }

        private void GetProductNo()
        {
            try
            {
                SQLConn.sqL = "SELECT ProductNo FROM Product ORDER BY ProductNo DESC";
                SQLConn.ConnDB();
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, SQLConn.conn);
                SQLConn.dr = SQLConn.cmd.ExecuteReader();

                if (SQLConn.dr.Read() == true)
                {
                    lblProductNo.Text = (Convert.ToInt32(SQLConn.dr["ProductNo"]) + 1).ToString();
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
                SQLConn.sqL = "INSERT INTO Product(P_Id,P_NamePrduct, P_Barcode, P_Price, P_CategoryID,P_CreateBy,P_CreateDate) VALUES('" + txtProductCode.Text + "', '" + txtDescription.Text + "', '" + barcode + "', '" + txtUnitPrice.Text.Replace(",", "") + "', '" + txtStocksOnHand.Text.Replace(",", "") + "', '" + txtReorderLevel.Text + "', '" + categoryID + "',@user,GetDate())";
                SQLConn.ConnDB();
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, SQLConn.conn);
                SQLConn.cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                SQLConn.cmd.ExecuteNonQuery();
                Interaction.MsgBox("Product successfully added.", MsgBoxStyle.Information, "Add Product");
                AddStockIn();
            }
            catch (Exception ex)
            {
                Interaction.MsgBox(ex.Message);
            }
            finally
            {
                SQLConn.cmd.Dispose();
                SQLConn.conn.Close();
            }
        }

        private void AddStockIn()
        {
            try
            {
                SQLConn.sqL = "INSERT INTO StockIn(ProductNo, Quantity, DateIn) Values('" + lblProductNo.Text + "', '" + txtStocksOnHand.Text + "', '" + System.DateTime.Now.ToString("MM/dd/yyyy") + "')";
                SQLConn.ConnDB();
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, SQLConn.conn);
                SQLConn.cmd.ExecuteNonQuery();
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

        private void Button3_Click(object sender, EventArgs e)
        {
            FrmSelectCategory flc = new FrmSelectCategory(this, true);
            flc.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (txtDescription.Text == "")
            {
                Interaction.MsgBox("Please enter product description");
                return;
            }

            if (txtUnitPrice.Text == "")
            {
                Interaction.MsgBox("Please enter Stocks On Hand");
                return;
            }


            if (txtStocksOnHand.Text == "")
            {
                Interaction.MsgBox("Please enter Stocks On Hand");
                return;
            }


            AddProducts();
            //  this.Hide();


        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddProductQuick_Load(object sender, EventArgs e)
        {
            GetProductNo();
        }
    }
}
