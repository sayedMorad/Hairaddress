using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace HairDresser.FRMs
{
    public partial class FrmReturnSales : Form
    {
        public FrmReturnSales()
        {
            InitializeComponent();
            createDTR();
           
        }
        Classes.Order clsOrder = new Classes.Order();
        private void ToolStripButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        DataTable DtReturn = new DataTable();
        void createDTR()
        {
            DtReturn.Columns.Add("Idproduct");
            DtReturn.Columns.Add("BarCode");
            DtReturn.Columns.Add("البند");
            DtReturn.Columns.Add("Qty");
            DtReturn.Columns.Add("Price");
            DtReturn.Columns.Add("Amount");
            DtReturn.Columns.Add("VoiceID");
            DGV_Products.DataSource = DtReturn;
            DGV_Products.Columns["Idproduct"].Visible = false;
            DGV_Products.Columns["VoiceID"].Visible = false;
        }
        private void txtIDOrder_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox7.Text != string.Empty)
            {
                int idOrder;
                int.TryParse(textBox7.Text, out idOrder);
                dataGridView2.DataSource = clsOrder.getDetailsOrderByOrder(idOrder);
                //dgv_DetailsOrder.Columns[""].Visible = false;
                //dgv_DetailsOrder.Columns[""].Visible = false;
            }
            else
            {
                MessageBox.Show("ادخل رقم الفاتورة ... ", "تنبية", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                textBox7.Focus();

            }           
        }
        private void dgv_DetailsOrder_DoubleClick(object sender, EventArgs e)
        {
            DataRow r = DtReturn.NewRow();
            r[0] = dataGridView2.CurrentRow.Cells["كود البند"].Value.ToString();
            r[1] = dataGridView2.CurrentRow.Cells[1].Value.ToString();
            r[2] = dataGridView2.CurrentRow.Cells[6].Value.ToString();
            r[3] = dataGridView2.CurrentRow.Cells["السعر"].Value.ToString();
            r[4] = dataGridView2.CurrentRow.Cells[3].Value.ToString();
            r[5] = dataGridView2.CurrentRow.Cells["الاجمالى"].Value.ToString();
            r[6] =textBox7.Text;
            DtReturn.Rows.Add(r);
            DGV_Products.DataSource = DtReturn;
            lblTotalAmount.Text = (from DataGridViewRow row in DGV_Products.Rows
                                   where row.Cells[5].FormattedValue.ToString() != string.Empty
                                   select Convert.ToDecimal(row.Cells[5].FormattedValue)).Sum().ToString();
            dataGridView2.Rows.RemoveAt(dataGridView2.CurrentRow.Index);

        }
        void clearAll()
        {
            DtReturn.Clear();
            DGV_Products.DataSource = DtReturn;

        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (DGV_Products!= null)
            {
                for (int i =0; i<DGV_Products.Rows.Count; i++)
                {
                    clsOrder.ProductID = Convert.ToInt32(DGV_Products.Rows[i].Cells[0].Value.ToString());
                    clsOrder.VoiceID = Convert.ToInt32(textBox7.Text);
                    clsOrder.Qty = Convert.ToInt32(DGV_Products.Rows[i].Cells[4].Value.ToString());
                    clsOrder.Price = Convert.ToDecimal(DGV_Products.Rows[i].Cells[3].Value.ToString());
                    clsOrder.AmountItem = Convert.ToDecimal(DGV_Products.Rows[i].Cells[5].Value.ToString());
                    clsOrder.ReturnSales();
                }
                clearAll();
            }
        }
        void ClearBox()
        {
            textBox1.Clear();
            txtnameserv.Clear();
            txtPrice.Clear();
            txtQty.Clear();
            txtAmountProdct.Clear();
        }
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                DataTable dtbl;
                if (textBox1.Text != string.Empty)
                {
                    dtbl = clsOrder.getProudectByBarcode(textBox1.Text);
                    if (dtbl.Rows.Count > 0)
                    {
                        txtnameserv.Text = dtbl.Rows[0][4].ToString();
                        txtQty.Text = Convert.ToString(1);
                        txtPrice.Text = dtbl.Rows[0][3].ToString();
                        decimal Qut = 1;
                        decimal Amount = Convert.ToDecimal(txtPrice.Text);
                        decimal totlAmount = System.Math.Round((Qut * Amount), 3);
                        txtAmountProdct.Text = totlAmount.ToString();

                        for (int i = 0; i < DGV_Products.Rows.Count - 1; i++)
                        {
                            if (DGV_Products.Rows[i].Cells[0].Value.ToString() == textBox1.Text)
                            {
                                int newQte;
                                newQte = Convert.ToInt32(DGV_Products.Rows[i].Cells[3].Value) + 1;

                                decimal totlAmountnew = System.Math.Round((newQte * Amount), 3);
                                DGV_Products.Rows[i].Cells[4].Value = totlAmountnew;
                                lblTotalAmount.Text = (from DataGridViewRow row in DGV_Products.Rows
                                                       where row.Cells[4].FormattedValue.ToString() != string.Empty
                                                       select Convert.ToDecimal(row.Cells[4].FormattedValue)).Sum().ToString();
                                return;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("المنتج غبر مسجل بقاعدة البيانات", "تنبية");
                        ClearBox();
                        textBox1.Focus();
                    }
                }
            }
        }

        private void DGV_Products_DoubleClick(object sender, EventArgs e)
        {
            DGV_Products.Rows.RemoveAt(DGV_Products.CurrentRow.Index);
        }

        private void TSMIDelRow_Click(object sender, EventArgs e)
        {
            DGV_Products.Rows.RemoveAt(DGV_Products.CurrentRow.Index);
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void ToolStripButton2_Click(object sender, EventArgs e)
        {

        }
    }
}
