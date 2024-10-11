using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HairDresser.FRMs;
using HairDresser.Classes;

namespace HairDresser.UC
{
    public partial class AddPartnershipForCustmer : UserControl
    {
        public AddPartnershipForCustmer()
        {
            InitializeComponent();
        }
        Classes.Partnership clsPart = new Classes.Partnership();
        Classes.Customer clsCustmer = new Classes.Customer();
        Classes.Payment clsPayment = new Payment();
        DataTable dt = new DataTable();
        public int CustmerID;
        public int TypePartID;
        public int PartnershipID;
        public string DatePart;
        public string NameCustmr;
        public decimal costLastPartner;
        public int Renew { get; set; }
        public decimal CostPart { get; set; }
        public bool IsNew { get; set; }
        public bool PayVisa { get; set; }
        private void AddPartnershipForCustmer_Load(object sender, EventArgs e)
        {
           
            dt = clsPart.GetPartnership();
            cboPartnership.DataSource = dt;
            cboPartnership.ValueMember = "Ps_ID";
            cboPartnership.DisplayMember = "Ps_NamePart";
            if(!IsNew)
            {
                Fill();
            }

        }
        void Fill()
        {
            txtNameCustmer.Text = NameCustmr;
            // cboPartnership.SelectedIndex =cboPartnership.Items.IndexOf(TypePartID);
            cboPartnership.SelectedValue = TypePartID;
            //MessageBox.Show(cboPartnership.SelectedIndex.ToString());
            btnPartner.Text = "تعديل ";
            dateTimePicker1.Value = Convert.ToDateTime(DatePart);
            btnDelete.Visible = true;
            chBox_Visa.Checked = PayVisa;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
               FrmChooseData frmChos = new FrmChooseData();
                frmChos.LoadData = clsCustmer.GetAllPartnership();
                frmChos.lblTitel.Text = "أخترالعميل";
                frmChos.ShowDialog();
                txtNameCustmer.Text = frmChos.Dgv_GetData.CurrentRow.Cells[1].Value.ToString();
                CustmerID = Convert.ToInt32(frmChos.Dgv_GetData.CurrentRow.Cells[0].Value);
            }
            catch
            {

            }

        }

        private void cboPartnership_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int v;
                int.TryParse(cboPartnership.SelectedValue.ToString(), out v);
                //IEnumerable<Int32> renew = (dt.AsEnumerable()
                //               .Where(row => row.Field<Int32>("Ps_ID") == v)
                //               .Select(row => row.Field<Int32>("ExpiredForMonth")));
                //Console.Write(renew.ToArray());
                //TypePartID = v;
                GetData(v);
                chBox_Visa_CheckedChanged(sender, e);

            }
            catch//(Exception ex)
            {
               // MessageBox.Show(ex.Message);
            }
        }
        decimal ValuePartnership=0;
        void GetData(int PartnerType)
        {
           DataTable Gdt= clsPart.GetPartnership(PartnerType);
            int _rnew;
            int.TryParse(Gdt.Rows[0]["ExpiredForMonth"].ToString(), out _rnew);
            Renew = _rnew;
            dateTimePicker2.Value= dateTimePicker1.Value.AddMonths(Renew);
            decimal.TryParse( Gdt.Rows[0]["Ps_CostPart"].ToString(),out ValuePartnership);
            txtValue.Text = ValuePartnership.ToString();
            //TypePartID = PartnerType;
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DocPrint.Print();
        }

        private void DocPrint_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics graphics = e.Graphics;

            Font regular = new Font(FontFamily.GenericSansSerif, 10.0f, FontStyle.Regular);
            Font regularDate = new Font(FontFamily.GenericSansSerif, 8.0f, FontStyle.Regular);
            Font bold = new Font(FontFamily.GenericSansSerif, 9.0f, FontStyle.Bold);
            Font bold2 = new Font(FontFamily.GenericSansSerif, 12.0f, FontStyle.Bold);
            Font reglr2 = new Font(FontFamily.GenericSansSerif, 8.0f, FontStyle.Regular);
            float[] dashvalue = { 5, 2, 5, 2 };
            Pen pendash = new Pen(Color.Gray, 1);
            pendash.DashPattern = dashvalue;
            //print header
            graphics.DrawString("مركز وردة الصباح للحناء والتجميل ", bold2, Brushes.Black, 45, 10);
            graphics.DrawString("سلطنة عمان - ولاية البريمى ", regular, Brushes.Black, 80, 30);
            graphics.DrawString("TEL : 968 - 92356448", regular, Brushes.Black, 80, 50);
            graphics.DrawLine(Pens.Black, 50, 70, 250, 70);
            graphics.DrawString("فاتورة اشتراك  ", bold, Brushes.Black, 120, 80);
            graphics.DrawLine(Pens.Black, 50, 100, 250, 100);

            // invoice Data
            
            string DateInv = "التاريخ : " + " " + dateTimePicker1.Value.ToShortDateString();
            string nameCustmer = "اسم العميل : " +txtNameCustmer.Text;
            graphics.DrawString(DateInv, regularDate, Brushes.Black, 10, 120);            
            graphics.DrawString(nameCustmer, regular, Brushes.Black, 10, 140);
            //print items           
            graphics.DrawLine(Pens.Black, 10, 180, 280, 180);

            graphics.DrawString("  تاريخ الاشتراك   |نوع الاشتراك       |القيمة  | تاريخ الانتهاء", bold, Brushes.Black, 10, 160);
            graphics.DrawLine(Pens.Black, 10, 180, 280, 180);
            
            int yx = 190;
            graphics.DrawString(dateTimePicker1.Value.ToShortDateString(), regular, Brushes.Black, 190, yx);
            graphics.DrawString(cboPartnership.Text, regular, Brushes.Black, 110, yx);
            graphics.DrawString(txtValue.Text, regular, Brushes.Black, 70, yx);
            graphics.DrawString(dateTimePicker2.Value.ToShortDateString(), regular, Brushes.Black, 10, yx);
            
            //print footer
            //...
            graphics.DrawLine(Pens.Black, 10, yx + 20, 280, yx + 20);    
            graphics.DrawLine(pendash, new Point(10, yx + 90), new Point(280, yx + 90));
            graphics.DrawString("Designe By Abna-mattar.com", reglr2, Brushes.Gray, 10, yx + 100);
            graphics.DrawLine(pendash, new Point(10, yx + 115), new Point(280, yx + 115));
            regular.Dispose();
            bold.Dispose();
            bold2.Dispose();
            reglr2.Dispose();
            // Check to see if more pages are to be printed.
            //e.HasMorePages;
        }
        public void VisaPayment()
        {
            clsPayment.CustomerId = CustmerID;
            clsPayment.IdOrder = 0;
            clsPayment.ValuePayment = decimal.Parse(txtValue.Text);
            clsPayment.DatePay = DateTime.Now.ToShortDateString();
            if (chBox_Visa.Checked)
                clsPayment.AddVisaPayment();
        }
        private void btnPartner_Click(object sender, EventArgs e)
        {
            if (IsNew)
            {
                if (txtNameCustmer.Text != string.Empty)
                {
                    clsPart.TypePartner = Convert.ToInt32(cboPartnership.SelectedValue);
                    decimal amount;

                    decimal.TryParse(txtValue.Text, out amount);
                    clsPart.CostPartner = amount;
                    clsPart.DatePart = dateTimePicker1.Value.ToShortDateString();
                    clsPart.RenewPart = dateTimePicker2.Value.ToShortDateString();
                    if (chBox_Visa.Checked)
                        clsPart.IsPayedVisa = true;
                    else
                    {
                        clsPart.IsPayedVisa = false;
                    }

                    if (User.CurrentUserShiftID > 0)
                    {
                        if (clsPart.addPartnerShip(CustmerID))
                        {
                            if (MessageBox.Show("هل تريد طباعة فاتورة للاشتراك ؟؟", "سؤال", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                btnPrint_Click(sender, e);
                            }
                            if (chBox_Visa.Checked)
                            {
                                VisaPayment();
                            }
                            txtNameCustmer.Clear();
                            txtValue.Clear();
                            dateTimePicker2.Value = DateTime.Now;
                            cboPartnership.SelectedIndex = -1;
                            chBox_Visa.Checked = false;
                            CustmerID = 0;
                        }
                    }
                    else
                    {
                        MessageBox.Show("الدرج مغلق , برجاء فتح الدرج ثم تسجيل الاشنراك");
                        NewShift1 shift = new NewShift1();
                        shift.ShowDialog();
                    }

                }
                else
                {
                    MessageBox.Show("لم يتم اختيار العميل");
                    button1.Focus();
                }

            }
            else
            {
                if (User.CurrentUserShiftID > 0)
                {
                    clsPart.IdPartner = PartnershipID;
                    clsPart.TypePartner = Convert.ToInt32(cboPartnership.SelectedValue);
                    clsPart.CustmerId = CustmerID;
                    clsPart.DatePart = dateTimePicker1.Value.ToShortDateString();
                    clsPart.RenewPart = dateTimePicker2.Value.ToShortDateString();
                    decimal cost;
                    decimal.TryParse(txtValue.Text, out cost);
                    clsPart.CostPartner = cost;
                    if (clsPart.updatePartnership())
                    {
                        decimal c;
                        c = costLastPartner - cost;
                        if (clsPart.InsertExpensWhenDelorUpdate(c))
                            MessageBox.Show("Update Successful!");
                    }

                }
                else
                {
                    MessageBox.Show("الدرج مغلق , برجاء فتح الدرج ثم تسجيل الاشنراك");
                    NewShift1 shift = new NewShift1();
                    shift.ShowDialog();
                }

            }

        }

        private void DateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            int typ;
            int.TryParse(cboPartnership.SelectedValue.ToString(),out typ);
            GetData(typ);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (User.CurrentUserShiftID > 0)
            {
                clsPart.IdPartner = PartnershipID;
                if (clsPart.DelPartnership())
                {
                    if (clsPart.InsertExpensWhenDelorUpdate(costLastPartner))
                        this.Dispose();
                }
            }
            else
            {
                MessageBox.Show("الدرج مغلق , برجاء فتح الدرج ثم تسجيل الاشنراك");
                NewShift1 shift = new NewShift1();
                shift.ShowDialog();
            }
            
        }

        private void DateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void chBox_Visa_CheckedChanged(object sender, EventArgs e)
        {
            if(chBox_Visa.Checked)
            {
                decimal tot =Math.Round((ValuePartnership * Convert.ToDecimal(.025))+ ValuePartnership,3);
                txtValue.Text = tot.ToString();
            }
            else
            {
                txtValue.Text =ValuePartnership.ToString();
            }
        }
    }
}
