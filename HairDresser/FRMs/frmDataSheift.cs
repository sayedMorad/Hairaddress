using HairDresser.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace HairDresser.FRMs
{
    public partial class frmDataSheift : Form
    {
        public frmDataSheift()
        {
            Thread.CurrentThread.CurrentUICulture
             = new System.Globalization.CultureInfo(Properties.Settings.Default.Lang);
            InitializeComponent();
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        Classes.BoxShift clsShift = new Classes.BoxShift();

        private void FrmDataSheift_Load(object sender, EventArgs e)
        {
            fill();
            if (!User.AdminOK)
            {
                label1.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                lblSales.Visible = false;
                lblValueDarg.Visible = false;
                lblValueStart.Visible = false;
            }
        }
        void fill()
        {
            if (User.CurrentUserShiftID > 0)
            {
                DataTable dt= clsShift.GetCurrantShiftAmount();
                lblExpenses.Text =dt.Rows[0]["مصروفات الشيفت"].ToString();
                lblSales.Text = dt.Rows[0]["مبيعات الشيفت"].ToString();
                lblValueDarg.Text = dt.Rows[0]["BoxValue"].ToString();
                lblName.Text = dt.Rows[0]["الكاشير"].ToString();
                lblCode.Text = dt.Rows[0]["الكود"].ToString();
                lblStart.Text = dt.Rows[0]["بداية الشفت"].ToString();
                lblEnd.Text = dt.Rows[0]["وقت نهاية الشفت"].ToString();
                lblValueStart.Text = dt.Rows[0]["قيمة البداية"].ToString();
                lblVisaValue.Text = dt.Rows[0]["SumVisaPay"].ToString();
                lblReturnShift.Text = dt.Rows[0]["Refounds"].ToString();
                lblBankRecved.Text= dt.Rows[0]["SumBankRec"].ToString();
                DataTable dtpart = clsShift.GetSumPartanerbyShift();
                DataTable dtPayed = clsShift.GetSumPayedBeforOrderbyShift();
                if(dtpart.Rows.Count>0)
                    lblPartner.Text = dtpart.Rows[0]["value"].ToString();

                if(dtPayed.Rows.Count>0)
                    lblPayedBefore.Text = dtPayed.Rows[0]["value"].ToString();


            }

        }

        private void Label13_Click(object sender, EventArgs e)
        {

        }

        private void Label14_Click(object sender, EventArgs e)
        {

        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }
    }
}
