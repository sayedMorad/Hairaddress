using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using HairDresser.Classes;
namespace HairDresser.FRMs
{
    public partial class FrmMainBoxIncome1 : Form
    {

        Classes.MainSafe clsMainSafe = new MainSafe();

        public FrmMainBoxIncome1()
        {
            InitializeComponent();
        }

        private void btn_Open_Click(object sender, EventArgs e)
        {


        }

        private void NewShift_Load(object sender, EventArgs e)
        {
            dgv.DataSource = clsMainSafe.GetAllSendToSafe();
            dgv.Columns["تاريخ الأرسال"].Width =110;
        }


        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int _ID = 0;
            int.TryParse(dgv.SelectedRows[0].Cells[0].Value.ToString(), out _ID);
            clsMainSafe.CloseShift(_ID);
            dgv.DataSource = clsMainSafe.GetAllSendToSafe();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmInability frm = new FrmInability();            
            frm.ShiftId = Convert.ToInt32(dgv.CurrentRow.Cells["رقم الوردية"].Value.ToString());
            frm.txtShiftCode.Text = frm.ShiftId.ToString();
            frm.InabilityAmount = Convert.ToDecimal(dgv.CurrentRow.Cells["عجز الوردية"].Value.ToString());
            //int index = frm.cboWorker.FindString(dgv.CurrentRow.Cells["الكاشير"].Value.ToString());
            frm.CasherName = dgv.CurrentRow.Cells["الكاشير"].Value.ToString();
            frm.ShowDialog();
        }
    }
}
