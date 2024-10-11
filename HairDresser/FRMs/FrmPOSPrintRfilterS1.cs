using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace HairDresser.FRMs
{
    public partial class FrmPOSPrintRfilterS1 : Form
    {
        public FrmPOSPrintRfilterS1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if ((rbStocksIn.Checked == false) && (rbStocksOut.Checked == false))
            {
                Interaction.MsgBox("Please select report by Stocks-In or Stocks-Out", MsgBoxStyle.Information, "Select Report");
                return;
            }

            if (rbStocksIn.Checked == true)
            {

                FrmPOSPrintStokin1 rs = new FrmPOSPrintStokin1(dtpStartDate.Value, dtpEndDate.Value);
                rs.Show();
            }

            if (rbStocksOut.Checked == true)
            {
                FrmPOSReportStokout1 rs = new FrmPOSReportStokout1(dtpStartDate.Value, dtpEndDate.Value);
                rs.Show();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rbStocksIn_CheckedChanged(object sender, EventArgs e)
        {
            if (rbStocksIn.Checked == true)
            {
                rbStocksOut.Checked = false;
            }
        }

        private void rbStocksOut_CheckedChanged(object sender, EventArgs e)
        {
            if (rbStocksOut.Checked == true)
            {
                rbStocksIn.Checked = false;
            }
        }

        private void GroupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void btn_StockAll_Click(object sender, EventArgs e)
        {
            frmToPreviewGrid frmSource = new frmToPreviewGrid();
            UC.ExpGrid ucg = new UC.ExpGrid();
            this.Close();
            frmSource.pnlSource.Controls.Add(ucg);
            frmSource.lblTitle.Text = " المخزون ";
           
            Classes.Products clsproduct = new Classes.Products();
           // ucg.SetLoadData() = clsproduct.GetAllStock();
            ucg.dgv_Data.DataSource =ucg.LoadData;
            ucg.Dock = DockStyle.Fill;
            ucg.BringToFront();
            ucg.Visible = true;
            
            frmSource.ShowDialog();
        }
    }
}
