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
    public partial class FrmPreviewSales : Form
    {
        public FrmPreviewSales()
        {
            InitializeComponent();
        }

        private void rbStocksIn_CheckedChanged(object sender, EventArgs e)
        {

        }
        Classes.Order clsOrder = new Classes.Order();

        private void button3_Click(object sender, EventArgs e)
        {
            DateTime Start = new DateTime(dtpStartDate.Value.Year, dtpStartDate.Value.Month, dtpStartDate.Value.Day, 00, 00, 00);
            DateTime End = new DateTime(dtpEndDate.Value.Year, dtpEndDate.Value.Month, dtpEndDate.Value.Day, 23, 59, 59);
            if ((rbSalesAll.Checked == false) && (rbShiftAll.Checked == false))
            {
               MessageBox.Show("Please select Filter by Sales or Sheft", "Select Filter",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
               return;
            }
            if (rbSalesAll.Checked)
            {
                FrmPreviewData frmPreview = new FrmPreviewData();
                frmPreview.dtData = clsOrder.GetAllShift(Start, End);
                frmPreview.dgv_LoadData.DataSource=frmPreview.dtData;
                frmPreview.Daystart = Start;
                frmPreview.DayEnd = End;
                frmPreview.FrmName = "Sales";
                frmPreview.lblTiltal.Text = "عـــرض المبيعات";
                frmPreview.ShowDialog();
            }
            if (rbShiftAll.Checked)
            {
                FrmPreviewData frmPreview = new FrmPreviewData();
                frmPreview.dtData = clsOrder.GetShiftAmount(Start, End);
                frmPreview.dgv_LoadData.DataSource = frmPreview.dtData;
                frmPreview.Daystart = Start;
                frmPreview.DayEnd = End;
                frmPreview.FrmName = "Shifts";
                frmPreview.lblTiltal.Text = "عــــرض الورديات";
                frmPreview.ShowDialog();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RbShiftAll_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
