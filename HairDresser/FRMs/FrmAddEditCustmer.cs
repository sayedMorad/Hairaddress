using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using HairDresser.Classes;

namespace HairDresser.FRMs
{
    public partial class FrmAddEditCustmer : Form
    {
        int CustmerID;
        SqlConnection LocalCon;
        public FrmAddEditCustmer(int Custm )
        {
            Thread.CurrentThread.CurrentUICulture
               = new System.Globalization.CultureInfo(Properties.Settings.Default.Lang);
            InitializeComponent();
            CustmerID = Custm;
            LocalCon = new SqlConnection(Connection.connection_string);
        }

        private void AddCustmer()
        {
            try
            {
                SQLConn.sqL = "INSERT INTO CUSTMER(Name, TEL,EMAIL,Address,CreateBy,CreateDate,IsSubscrptionOK) VALUES(N'" + txtCatName.Text + "', '" + txtTelphone.Text + "', '"+txtMail.Text +"', '" + txtAddress.Text + "',@user,GetDate(),0)";
                // SQLConn.ConnDB();
                //SqlConnection con = Classes.Connection.Connect();
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                string nameCustmr = txtCatName.Text;
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, LocalCon);// con);
                SQLConn.cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
               // SQLConn.cmd.Parameters.AddWithValue("@name", nameCustmr);
                SQLConn.cmd.ExecuteNonQuery();
                Interaction.MsgBox("New Custmerr successfully added.", MsgBoxStyle.Information, "Add Custmer");
                //con.Close();
            }
            catch (Exception ex)
            {
                Interaction.MsgBox(ex.ToString());
                MessageBox.Show(ex.Message);
            }
            finally
            {
                SQLConn.cmd.Dispose();
                SQLConn.conn.Close();

            }
        }

        private void UpdateCustmer()
        {
            try
            {
                SQLConn.sqL = "UPDATE CUSTMER SET Name=N'" + txtCatName.Text + "' , TEL = '" + txtTelphone.Text + "', EMail = '" + txtMail.Text + " WHERE ID = '" + CustmerID + "'";
                //SQLConn.ConnDB();
                SqlConnection con = Classes.Connection.Connect();
                string nameCat = txtCatName.Text ;
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, con);
               // SQLConn.cmd.Parameters.AddWithValue("@name", nameCat);
                SQLConn.cmd.ExecuteNonQuery();
                Interaction.MsgBox("Custmer successfully updated.", MsgBoxStyle.Information, "Update Custmer");
                con.Close();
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

        private void button3_Click(object sender, EventArgs e)
        {
            if (SQLConn.adding == true)
            {
                if(txtCatName.Text!= string.Empty)
                {
                    AddCustmer();
                }
                else
                {
                    MessageBox.Show("ادخل اسم للعميل ");
                    txtCatName.Focus();
                   //
                }
                   
            }
            else
            {
                UpdateCustmer();

            }
            if (System.Windows.Forms.Application.OpenForms["Frm"] != null)
            {
                (System.Windows.Forms.Application.OpenForms["FrmListCategories"] as FrmListCategories).LoadCategories("");
            }

            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
