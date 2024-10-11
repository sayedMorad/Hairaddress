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
//using System.Data;
using HairDresser.Classes;

namespace HairDresser.FRMs
{
    public partial class FrmRestore1 : Form
    {
        public FrmRestore1()
        {
            InitializeComponent();
        }
        public SqlConnection LocalCon;
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnRestor_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                string filename;
                if (txtPath.Text != string.Empty)
                {
                    filename = txtPath.Text;
                    string sql = "ALTER Database HairDresserDB SET OFFLINE WITH ROLLBACK IMMEDIATE; Restore Database HairDresserDB from disk='" + filename + "'";
                      SqlCommand sqlcom = new SqlCommand(sql, LocalCon);
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    sqlcom.ExecuteNonQuery();
                    txtPath.Clear();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = openFileDialog1.FileName;
            }
        }

        private void FrmRestore_Load(object sender, EventArgs e)
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }
    }
}
