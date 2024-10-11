using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
//using System.Data;
using System.Data.SqlClient;
using HairDresser.Classes;

namespace HairDresser.FRMs
{
    public partial class FrmBackUp1 : Form
    {
        public FrmBackUp1()
        {
            InitializeComponent();

        }
        string path;
        public SqlConnection LocalCon;
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = folderBrowserDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                txtPath.Text = folderBrowserDialog1.SelectedPath;
                path = folderBrowserDialog1.SelectedPath;
            }
        }

        private void btnBackUp_Click(object sender, EventArgs e)
        {
            try
            {
                if (path != string.Empty)
                {
                    string Day = DateTime.Now.ToShortDateString();
                    Day = Day.Replace("/", "-");
                    string timenow = DateTime.Now.ToLongTimeString();
                    timenow = timenow.Replace(":", "-");
                    string fileName = path + "\\db " + Connection.DBName +  Day + " " + timenow;
                    string sqlString = $"Backup Database {Connection.DBName} to disk='" + fileName + ".bak'";
                    SqlCommand command = new SqlCommand(sqlString, LocalCon);
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    command.ExecuteNonQuery();

                    txtPath.Clear();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmBackUp_Load(object sender, EventArgs e)
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }
    }
}
