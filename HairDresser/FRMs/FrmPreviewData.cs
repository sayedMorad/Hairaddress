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
    public partial class FrmPreviewData : Form
    {
        public FrmPreviewData()
        {
            InitializeComponent();
        }
        Classes.Order clsOrder = new Classes.Order();

        public DataTable dtData;
        public DateTime Daystart { get; set; }
        public DateTime DayEnd { get; set; }
        public string FrmName { get; set; }
        void ResizeDT()
        {
            this.dgv_LoadData.RowHeadersWidth = 28;
            this.dgv_LoadData.Columns[0].Width = 70;
            this.dgv_LoadData.Columns[1].Width = 170;
            dgv_LoadData.Columns[2].Width = 90;
            dgv_LoadData.Columns[3].Width = 90;
            dgv_LoadData.Columns[4].Width = 90;
          //  dgv_LoadData.Columns[5].Width = 80;

        }
        private void FrmPreviewData_Load(object sender, EventArgs e)
        {
            if (FrmName == "Sales")
            {
                if (dtData != null)
                {
                    ResizeDT();
                    object sumObject;
                    sumObject = dtData.Compute("Sum(الإجمالى)", "");

                    decimal tot = dtData.AsEnumerable().Sum(y => y.Field<decimal>("الإجمالى"));

                    lblAmount.Text = sumObject.ToString();
                    /* DataRow[] dr = dtData.Select("SUM(الخصم الممنوح)");
                     lblAmountDiscount.Text = Convert.ToString(dr[0]);*/
                    //lblAmountDiscount.Text = dtData.AsEnumerable().Sum(x => x.Field<decimal>("الخصم الممنوح")).ToString();
                    appear();
                    disappearSales();
                }
            }else if (FrmName == "Shifts")
            {
                if (dtData != null)
                {
                    appear();
                    //ResizeDT();
                    /*object sumObject;
                    sumObject = dtData.Compute("Sum(القيمة المسلمة)", "");
                    lblAmount.Text = sumObject.ToString();
                     DataRow[] dr = dtData.Select("SUM(الخصم الممنوح)");
                     lblAmountDiscount.Text = Convert.ToString(dr[0]);*/
                   // lblAmount.Text = dtData.AsEnumerable().Sum(x => x.Field<decimal>("القيمة المسلمة")).ToString();
                   // lblAmountDiscount.Text = dtData.AsEnumerable().Sum(x => x.Field<decimal>("مبيعات الشيفت")).ToString();
                    lblTital1.Text = "اجمالى المسلم :";
                    lblTital2.Text = "اجمالى المبيعات :";

                }
            }
            if (dtData != null)
                accountColume();

        }

      
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmPreview frmPre = new FrmPreview();
            if(FrmName== "Shifts")
            {
                try
                {
                    int ShieftId;
                    int.TryParse(dgv_LoadData.CurrentRow.Cells[0].Value.ToString(), out ShieftId);
                    DataTable ShDT = clsOrder.GetAllShift(ShieftId);
                    frmPre.dgvLoadData.DataSource = ShDT;
                    frmPre.lblAmount.Text = ShDT.AsEnumerable().Sum(x => x.Field<decimal>("الإجمالى")).ToString();
                    frmPre.lblAmountFreePayed.Text = ShDT.AsEnumerable().Where(y => y.Field<bool>("مدفوعه مسبقا") != false).Sum(x => x.Field<decimal>("الإجمالى")).ToString();
                    frmPre.lblAmountFreePayed.Visible = true;
                    frmPre.label2.Visible = true;
                    frmPre.lblTitalAddress.Text = "تفاصيل الشيفت";
                    frmPre.ShowDialog();

                }
                catch
                {

                }
                
            }else if (FrmName== "Sales")
            {
                try
                {
                    int orderId;
                    int.TryParse(dgv_LoadData.CurrentRow.Cells[0].Value.ToString(), out orderId);
                    DataTable dt = clsOrder.getDetailsOrderByOrder(orderId);
                    frmPre.dgvLoadData.DataSource = dt;
                    frmPre.lblAmount.Text = dt.AsEnumerable().Sum(x => x.Field<decimal>("الاجمالى")).ToString();
                    frmPre.lblTitalAddress.Text = " تفاصيل مبيعات رقم " + orderId.ToString();
                    frmPre.ShowDialog();
                }
                catch
                {

                }
                
            }
        }
        void appear()
        {
            lblTitleCash.Visible = true;
            lblTitlePartner.Visible = true;
            lblTitlePaybefore.Visible = true;
            lblTitleVisa.Visible = true;
            lblVisa.Visible = true;
            lblPayBefore.Visible = true;
            lblCash.Visible = true;
            lblPartner.Visible = true;
            lblTitleExpenses.Visible = true;
            lblExpenses.Visible = true;
            label12.Visible = true;
            label11.Visible = true;
        }
        void disappear()
        {
            lblTitleCash.Visible = false;
            lblTitlePartner.Visible = false;
            lblTitlePaybefore.Visible = false;
            lblTitleVisa.Visible = false;
            lblTitleExpenses.Visible = false;
            lblVisa.Visible = false;
            lblPayBefore.Visible = false;
            lblCash.Visible = false;
            lblPartner.Visible = false;
            lblExpenses.Visible = false;
        }
        void disappearSales()
        {
            lblTitlePartner.Visible = true;

            lblTitleExpenses.Visible = false;
            lblPartner.Visible = true;
            lblExpenses.Visible = false;
            lblTitlePartner.Text = " الايداع البنكي :";
            label12.Visible = false;
            label11.Visible = false;
        }
        void accountColume()
        {
            if (FrmName == "Shifts")
            {
                decimal Sales = decimal.Parse(dtData.AsEnumerable().Sum(x => x.Field<decimal>("مبيعات الشيفت")).ToString());
                decimal VisaPaySales = decimal.Parse(dtData.AsEnumerable().Sum(x => x.Field<decimal>("VisaPay")).ToString());
                decimal Paybefore = decimal.Parse(dtData.AsEnumerable().Sum(x => x.Field<decimal>("مدفوع مسبقا")).ToString());
                lblAmount.Text = dtData.AsEnumerable().Sum(x => x.Field<decimal>("القيمة المسلمة")).ToString();
               // lblPartner.Text = dtData.AsEnumerable().Sum(x => x.Field<decimal>("الاشتراكات")).ToString();
                lblExpenses.Text = dtData.AsEnumerable().Sum(x => x.Field<decimal>("مصروفات الشيفت")).ToString();
                lblCash.Text = (Sales - (VisaPaySales + Paybefore)).ToString();

                lblVisa.Text = VisaPaySales.ToString();
                lblAmountDiscount.Text = Sales.ToString();
                lblPayBefore.Text = Paybefore.ToString();

                decimal BankPay = decimal.Parse(dtData.AsEnumerable().Sum(x => x.Field<decimal>("الإيداع البنكي")).ToString());
                label11.Text = BankPay.ToString();
                label12.Text = "الايداع البنكي:";


            }
            else if (FrmName == "Sales")
            {
                lblAmountDiscount.Text = dtData.AsEnumerable().Sum(x => x.Field<decimal>("الخصم الممنوح")).ToString();
                lblVisa.Text = dtData.AsEnumerable().Where(v => v.Field<bool>("دفع بالفيزا") == true).Sum(x => x.Field<decimal>("الإجمالى")).ToString();
                lblPayBefore.Text = dtData.AsEnumerable().Where(v => v.Field<bool>("مدفوعه مسبقا") == true).Sum(x => x.Field<decimal>("الإجمالى")).ToString();
                lblCash.Text = dtData.AsEnumerable().Where(v => v.Field<bool>("دفع بالفيزا") == false && v.Field<bool>("مدفوعه مسبقا") == false).Sum(x => x.Field<decimal>("الإجمالى")).ToString();
                lblPartner.Text = dtData.AsEnumerable().Where(v => v.Field<bool>("ايداع بنكى") == true).Sum(x => x.Field<decimal>("الإجمالى")).ToString();

            }
        }

        private void lblTitleCash_Click(object sender, EventArgs e)
        {

        }

        private void lblTital1_Click(object sender, EventArgs e)
        {

        }

        private void lblAmount_Click(object sender, EventArgs e)
        {

        }

        private void lblCash_Click(object sender, EventArgs e)
        {

        }

        private void lblTitlePaybefore_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
