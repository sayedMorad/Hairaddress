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
using System.Data.SqlClient;

//using MySql.Data.MySqlClient;

namespace HairDresser.FRMs
{
    public partial class FrmListCategories : Form
    {
        public int catgoryID;

        public FrmListCategories()
        {
            InitializeComponent();
        }

        public void LoadCategories(string strSearch)
        {
            try
            {
                SQLConn.sqL = "SELECT * FROM CATEGORIES WHERE Cg_CategoriesName LIKE '" + strSearch + "%' ORDER By Cg_CategoriesName";
               // SQLConn.ConnDB();
                SqlConnection con = Classes.Connection.Connect();
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, con);
                SQLConn.dr = SQLConn.cmd.ExecuteReader(CommandBehavior.CloseConnection);

                ListViewItem x = null;
                ListView1.Items.Clear();

                while (SQLConn.dr.Read() == true)
                {
                    x = new ListViewItem(SQLConn.dr["Cg_ID"].ToString());
                    x.SubItems.Add(SQLConn.dr["Cg_CategoriesName"].ToString());
                    x.SubItems.Add(SQLConn.dr["Cg_Description"].ToString());
                    ListView1.Items.Add(x);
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

        private void btnNew_Click(object sender, EventArgs e)
        {
            SQLConn.adding = true;
            SQLConn.updating = false;
            int init = 0;
            FrmAECategory aeC = new FrmAECategory(init);
           aeC.ShowDialog();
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
                    catgoryID = Convert.ToInt32(ListView1.FocusedItem.Text);
                    FRMs.FrmAECategory  aeC = new FRMs.FrmAECategory(catgoryID);
                    aeC.ShowDialog();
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
            SQLConn.strSearch = Interaction.InputBox("ENTER CATEGORY NAME.", "Search Category", " ");

            if (SQLConn.strSearch.Length >= 1)
            {
                LoadCategories(SQLConn.strSearch.Trim());
            }
            else if (string.IsNullOrEmpty(SQLConn.strSearch))
            {
                return;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmListCategory_Load(object sender, EventArgs e)
        {
            LoadCategories("");
        }

        private void picClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            Classes.Category clsCategory = new Classes.Category();
            if (ListView1.Items.Count == 0)
            {
                Interaction.MsgBox("Please select record to Delete", MsgBoxStyle.Exclamation, "DELETED");
                return;
            }
            try
            {
                if (string.IsNullOrEmpty(ListView1.FocusedItem.Text))
                {

                }
                else
                {
                    if(MessageBox.Show( " ؟ (" + ListView1.FocusedItem.SubItems[2].Text + " )هل انت متأكد من حذف فئة الخدمات المحددة ", "تنبية", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        catgoryID = Convert.ToInt32(ListView1.FocusedItem.Text);
                        clsCategory.ID = catgoryID;
                        if (clsCategory.Delete())
                        {
                            LoadCategories("");
                        }
                    }
                   
                }
            }
            catch
            {
                Interaction.MsgBox("Please select record to delete", MsgBoxStyle.Exclamation, "DELETE");
                return;
            }


        }
    }
}
