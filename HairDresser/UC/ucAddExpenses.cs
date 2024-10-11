using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace HairDresser.UC
{
    public partial class ucAddExpenses : UserControl
    {
        Classes.Expenses clsExpenses = new Classes.Expenses();
        DataTable dt = new DataTable();
        public int IdExp { get; set; }
        public int ProNo;
        public ucAddExpenses()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void ucAddExpenses_Load(object sender, EventArgs e)
        {
            dt = clsExpenses.GetItems();
            //cboExpen.DataSource = dt;
            //cboExpen.DisplayMember = "NameEnglish";
            //cboExpen.ValueMember = "ID Expenses";
        }

        private void cboExpen_SelectedIndexChanged(object sender, EventArgs e)
        {
            //int indx;
            //int.TryParse(cboExpen.SelectedValue.ToString(), out indx);
            //for (int i=0; i<dt.Rows.Count; i++)
            //{
            //    if (dt.Rows[i][0].ToString() == cboExpen.SelectedValue.ToString())
            //    {
            //        txtNameArbc.Text = dt.Rows[i][2].ToString();
            //    }
            //}

        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                FRMs.FrmChooseData frmChos = new FRMs.FrmChooseData();
                frmChos.LoadData = clsExpenses.GetItems();
                frmChos.Dgv_GetData.DataSource = frmChos.LoadData;
                frmChos.ShowDialog();
                txtName.Text = frmChos.Dgv_GetData.CurrentRow.Cells[1].Value.ToString();
                IdExp = Convert.ToInt32(frmChos.Dgv_GetData.CurrentRow.Cells[0].Value);
            }
            catch
            {

            }
           
        }

     
        private void button2_Click(object sender, EventArgs e)
        {
            clsExpenses.Value = Convert.ToDecimal(txtvalue.Text);
            clsExpenses.idItem = IdExp;

            clsExpenses.datePay = dateTimePicker1.Value.ToShortDateString();
           
            if (clsExpenses.Add())
            {
                txtName.Clear();
                txtvalue.Clear();
               
                button1.Focus();

            }

        }

        private void txtvalue_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
