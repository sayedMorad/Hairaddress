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
    public partial class FrmAECategory : Form
    {
        int categoryID;
        public FrmAECategory(int catID)
        {
            InitializeComponent();

            categoryID = catID;
        }

        private void GetCategoryNo()
        {
            try
            {
                SQLConn.sqL = "SELECT Cg_ID FROM Categories ORDER BY Cg_ID DESC";
               // SQLConn.ConnDB();
                SqlConnection con = Classes.Connection.Connect();
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, con);
                SQLConn.dr = SQLConn.cmd.ExecuteReader();

                if (SQLConn.dr.Read() == true)
                {
                    lblCategoryNo.Text = (Convert.ToInt32(SQLConn.dr["Cg_ID"]) + 1).ToString();
                }
                else
                {
                    lblCategoryNo.Text = "1";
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

        private void LoadUpdateCategory()
        {
            try
            {
                SQLConn.sqL = "SELECT * FROM Categories WHERE Cg_ID = '" + categoryID + "'";
                //SQLConn.ConnDB();
                SqlConnection con = Classes.Connection.Connect();
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, con);
                SQLConn.dr = SQLConn.cmd.ExecuteReader();

                if (SQLConn.dr.Read() == true)
                {
                    lblCategoryNo.Text = SQLConn.dr["Cg_ID"].ToString();
                    txtCatName.Text = SQLConn.dr["Cg_CategoriesName"].ToString();
                    txtDescription.Text = SQLConn.dr["Cg_Description"].ToString();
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

        private void AddCategory()
        {
            try
            {
                SQLConn.sqL = "INSERT INTO Categories(Cg_CategoriesName, Cg_Description) VALUES(@nameEng, @NameArabian)";
                // SQLConn.ConnDB();
                SqlConnection con = Classes.Connection.Connect();
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, con);
                SQLConn.cmd.Parameters.AddWithValue("@nameEng", txtCatName.Text);
                SQLConn.cmd.Parameters.AddWithValue("@NameArabian", txtDescription.Text);


                SQLConn.cmd.ExecuteNonQuery();
                Interaction.MsgBox("New category successfully added.", MsgBoxStyle.Information, "Add Category");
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

        private void UpdateCategory()
        {
            try
            {
                SQLConn.sqL = "UPDATE Categories SET Cg_CategoriesName= @NameEng, Cg_Description = @NameArabic WHERE Cg_ID = '" + categoryID + "'";
                //SQLConn.ConnDB();
                SqlConnection con = Classes.Connection.Connect();
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, con);
                SQLConn.cmd.Parameters.AddWithValue("@NameEng", txtCatName.Text);
                SQLConn.cmd.Parameters.AddWithValue("@NameArabic", txtDescription.Text);
                SQLConn.cmd.ExecuteNonQuery();
                Interaction.MsgBox("Category successfully updated.", MsgBoxStyle.Information, "Update Category");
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

        private void CLearFields()
        {
            lblCategoryNo.Text = "";
            txtCatName.Text = "";
            txtDescription.Text = "";
        }

        private void frmAddEditCategory_Load(object sender, EventArgs e)
        {
            if (SQLConn.adding == true)
            {
                lblTitle.Text = "Adding New Category";
                CLearFields();
                GetCategoryNo();
            }
            else
            {
                lblTitle.Text = "Updating Category";
                LoadUpdateCategory();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (SQLConn.adding == true)
            {
                AddCategory();
            }
            else
            {
                UpdateCategory();

            }
            if (System.Windows.Forms.Application.OpenForms["FrmListCategories"] != null)
            {
                (System.Windows.Forms.Application.OpenForms["FrmListCategories"] as FrmListCategories).LoadCategories("");
            }

            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GroupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Label6_Click(object sender, EventArgs e)
        {

        }

        private void Label3_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
