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
    public partial class FrmSelectCategory : Form
    {
        private FrmAddEditProduct frmProduct = null;
        private FrmAddProductQuick frmProductQuick = null;
        bool IsQuickAdd;
        public SqlConnection LocalCon;
        public FrmSelectCategory(Form callingForm, bool isQuickAdd)
        {
            InitializeComponent();

            if (isQuickAdd != true)
            {
                frmProduct = callingForm as FrmAddEditProduct;
            }
            else
            {
                frmProductQuick = callingForm as FrmAddProductQuick;
            }

            LocalCon = Classes.Connection.Connect();
            IsQuickAdd = isQuickAdd;
        }

        private void LoadCategory()
        {
            try
            {
                if (LocalCon.State == ConnectionState.Closed)
                {
                    LocalCon.Open();
                }
                SQLConn.sqL = "SELECT * FROM Categories WHERE [Cg_CategoriesName] + [Cg_Description] LIKE '%" + txtCatName.Text + "%'  ORDER BY Cg_CategoriesName ";
                //SQLConn.ConnDB();

                SQLConn.cmd = new SqlCommand(SQLConn.sqL, LocalCon);
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                SQLConn.dr = SQLConn.cmd.ExecuteReader();

                ListViewItem x = null;
                ListView1.Items.Clear();

                while (SQLConn.dr.Read() == true)
                {
                    x = new ListViewItem(SQLConn.dr["Cg_ID"].ToString());
                    x.SubItems.Add(SQLConn.dr["Cg_CategoriesName"].ToString());
                    x.SubItems.Add(SQLConn.dr["Cg_Description"].ToString());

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
                LocalCon.Close();
                //SQLConn.dr.Close();
            }
        }

        private void picClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmSelectCategory_Load(object sender, EventArgs e)
        {
            LoadCategory();
        }

        private void txtCatName_TextChanged(object sender, EventArgs e)
        {
            LoadCategory();
        }

        private void ListView1_DoubleClick(object sender, EventArgs e)
        {

            int id = Convert.ToInt32(ListView1.FocusedItem.Text);

            if (IsQuickAdd != true)
            {
                this.frmProduct.CategoryID = id;
                this.frmProduct.Category = ListView1.FocusedItem.SubItems[1].Text;
            }
            else
            {
                this.frmProductQuick.CategoryID = id;
                this.frmProductQuick.Category = ListView1.FocusedItem.SubItems[1].Text;
            }

            this.Close();
        }


    }
}
