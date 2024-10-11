using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HairDresser.FRMs
{
    public partial class FrmSMS : Form
    {
        public FrmSMS()
        {
            InitializeComponent();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        Classes.SMS clsSms = new Classes.SMS();
        void fill()
        {
           
            DataTable dt = clsSms.GetData();
            if (dt.Rows.Count > 0)
            {
                txtAPI.Text = dt.Rows[0]["SMS_API"].ToString();
                txtID.Text = dt.Rows[0]["SMS_ID"].ToString();
                txtNameSander.Text = dt.Rows[0]["SMS_NameSander"].ToString();
                txtPhone.Text = dt.Rows[0]["SMS_PhoneNumberSend"].ToString();
                Boolean allowSend;
                Boolean.TryParse(dt.Rows[0]["SMS_AllowSend"].ToString(),out allowSend);
                txtVatPercentag.Text = dt.Rows[0]["VATpercent"].ToString();
                checkBox1.Checked = allowSend;
            }
           

        }
        private void FrmSMS_Load(object sender, EventArgs e)
        {
            fill();
        }
        void txtEnable()
        {
            txtAPI.Enabled = false;
            txtNameSander.Enabled = false;
            txtPhone.Enabled = false;
            checkBox1.Enabled = false;
            btnSaveUpdate.Enabled = false;
            txtVatPercentag.Enabled = false;
        }
        private void btn_OpenTXT_Click(object sender, EventArgs e)
        {
            txtAPI.Enabled = true;
            txtNameSander.Enabled = true;
            txtPhone.Enabled = true;
            checkBox1.Enabled = true;
            btnSaveUpdate.Enabled = true;
            txtVatPercentag.Enabled = true;
        }

        private void btnSaveUpdate_Click(object sender, EventArgs e)
        {
            clsSms.ID = int.Parse(txtID.Text);
            decimal vat;
            decimal.TryParse(txtVatPercentag.Text, out vat);
            if (clsSms.UpDate(txtNameSander.Text, txtPhone.Text, txtAPI.Text, vat,checkBox1.Checked))
            {
                txtEnable();
            }
        }

        private void txtVatPercentag_KeyPress(object sender, KeyPressEventArgs e)
        {

            char sp = Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != sp)
            {
                e.Handled = true;
            }
        }
    }
}
