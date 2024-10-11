using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using HairDresser.Classes;
namespace HairDresser.FRMs
{
    public partial class NewShift1 : Form
    {
        Classes.Box clsBox = new Classes.Box();
        BoxShift clsBoxShift = new BoxShift();
       
       
        int ShiftID = 0;
        public string _remark { get; set; }
        public NewShift1()
        {
            InitializeComponent();
        }
        private decimal ParseDecimal(string input, decimal defaultValue = 0)
        {
            decimal value;
            return decimal.TryParse(input, out value) ? value : defaultValue;
        }
        private void UpdateUIState()
        {
            bool isShiftOpen = User.CurrentUserShiftID > 0;
            btn_Open.Enabled = !isShiftOpen;
            cbo_Box.Enabled = !isShiftOpen;
            btn_Close.Enabled = isShiftOpen;
            txtSendValue.Enabled = isShiftOpen;
            button1.Enabled = isShiftOpen;
        }
        private void btn_Open_Click(object sender, EventArgs e)
        {
            try
            {
               // string encryptedPassword = EncryptionHelper.Encrypt("zwee oxol pbzm krra");
              
                Classes.BoxShift clsBoxShift = new Classes.BoxShift();
                int _BoxId = 0;
                if (cbo_Box.SelectedValue != null && int.TryParse(cbo_Box.SelectedValue.ToString(), out _BoxId))
                {
                    clsBoxShift.BoxID = _BoxId;
                }
                else
                {
                    MessageBox.Show("Please select a valid box.");
                    return;
                }

                decimal _Value = ParseDecimal(lblValue.Text);
                clsBoxShift.OpenActualValue = AcualValueBox("Open");
                clsBoxShift.NotesOpen = _remark;
                clsBoxShift.Add(_Value);
                //btn_Open.Enabled = false;
                //cbo_Box.Enabled = false;
                UpdateUIState();
                clsBoxShift.GetCasherCurrentShift(User.CurrentUserID);
                User.CurrentUserShiftID = clsBoxShift.ID;
                User.CurrentUserBoxID = clsBoxShift.BoxID;

                this.Close();
            }
            catch(Exception ex)
            {
                // Log the error to a file or database
                File.AppendAllText("ErrorLog.txt", $"{DateTime.Now}: {ex.Message}{Environment.NewLine}");
                MessageBox.Show("An error occurred. Please contact support.");
                this.Close();
            }
        }

        private void NewShift_Load(object sender, EventArgs e)
        {
            FillBox();
            if (User.CurrentUserShiftID > 0)
            {
                //cbo_Box.SelectedValue = User.CurrentUserBoxID;
                //btn_Open.Enabled = false;
                //cbo_Box.Enabled = false;
                UpdateUIState();
                clsBoxShift.GetCasherCurrentShift(User.CurrentUserID);
                ShiftID = clsBoxShift.ID;
                lblBoxName.Text = clsBoxShift.BoxName;

                lblstartDate.Text = clsBoxShift.StartDate.ToString();
                lblStartValue.Text = clsBoxShift.OpenActualValue.ToString();
                lblBoxValue.Text = clsBoxShift.CurrentValue.ToString();
                // txtSendValue.Text = clsBoxShift.CurrentValue.ToString();
                txtSendValue.Text = 0.ToString();

            }
            else
            {
                GetBoxData();
                //btn_Close.Enabled = false;
                //txtSendValue.Enabled = false;
                //button1.Enabled = false;
                UpdateUIState();
            }
        }

        void FillBox()
        {
            cbo_Box.DataSource = clsBox.GetAllAvailable();
            cbo_Box.DisplayMember = "Name";
            cbo_Box.ValueMember = "ID";
        }

        private void cbo_Box_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetBoxData();
        }
        void GetBoxData()
        {
            try
            {
                if (cbo_Box.SelectedValue != null)
                {
                    int _ID;
                    int.TryParse(cbo_Box.SelectedValue.ToString(), out _ID);
                    clsBox.GetRecord(_ID);
                    lblValue.Text = clsBox.AcualValueClosed.ToString();
                }
                else
                {
                    // Handle the case where SelectedValue is null
                    lblValue.Text = "No selection";
                }
            }
            catch(Exception ex)
            {
                // Log the error to a file or database
                File.AppendAllText("ErrorLog.txt", $"{DateTime.Now}: {ex.Message}{Environment.NewLine}");
                MessageBox.Show("An error occurred. Please contact support.");
            }
        }
        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSendValue_TextChanged(object sender, EventArgs e)
        {
            /*
             تم الغاء هذا الكود حتي لا نربط التكيتس بالقيمة في الدرج
             */
            decimal boxValue = 0;
            decimal.TryParse(lblBoxValue.Text, out boxValue);

            decimal SendValue = 0;
            decimal.TryParse(txtSendValue.Text, out SendValue);
            decimal remind ;
            remind = boxValue - SendValue;
            if ( SendValue > boxValue)
            {
                remind = 0;
                 //lblremind.Text = lblBoxValue.Text;
                 // return;
            }
           
            lblremind.Text = remind.ToString();
            
        }
        void SendSMS(string msg)
        {
            Classes.SMS clsSms = new SMS();
            DataTable dt = clsSms.GetData();
           
           // lblSender.Text = "SayedMorad";
           // lbl_API.Text = "gcPcmYQpdxo-YoMjDesmvFFfjBc2K8KnPtyfHVykGL";
            String result;
            string apiKey= "";//= lbl_API.Text;
            string numbers="";// = txtNumber.Text; // in a comma seperated list
            string message = msg;
            string send = "";
            bool allow = false;
            if (dt.Rows.Count > 0)
            {
                apiKey = dt.Rows[0]["SMS_API"].ToString();
                send = dt.Rows[0]["SMS_NameSander"].ToString();
                numbers = dt.Rows[0]["SMS_PhoneNumberSend"].ToString();
                allow = bool.Parse(dt.Rows[0]["SMS_AllowSend"].ToString());
            }
             

            String url = "https://api.txtlocal.com/send/?apikey=" + apiKey + "&numbers=" + numbers + "&message=" + message + "&sender=" + send;
            //refer to parameters to complete correct url string

            StreamWriter myWriter = null;
            HttpWebRequest objRequest = (HttpWebRequest)WebRequest.Create(url);
            if (allow == true)
            {
                objRequest.Method = "POST";
                objRequest.ContentLength = Encoding.UTF8.GetByteCount(url);
                objRequest.ContentType = "application/x-www-form-urlencoded";
                try
                {
                    myWriter = new StreamWriter(objRequest.GetRequestStream());
                    myWriter.Write(url);
                }
                catch (Exception ex)
                {
                    // Log the error to a file or database
                    File.AppendAllText("ErrorLog.txt", $"{DateTime.Now}: {ex.Message}{Environment.NewLine}");
                    MessageBox.Show("An error occurred. Please contact support.");
                }
                finally
                {
                   // myWriter.Close();
                }

                HttpWebResponse objResponse = (HttpWebResponse)objRequest.GetResponse();
                using (StreamReader sr = new StreamReader(objResponse.GetResponseStream()))
                {
                    result = sr.ReadToEnd();
                    // Close and clean up the StreamReader
                    sr.Close();
                }
                MessageBox.Show(result);
            }
            
        }
        decimal _SendValue = 0;

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                decimal _EndValue , _StayValue,Acual;
                _EndValue =ParseDecimal(lblBoxValue.Text);
                decimal.TryParse(txtSendValue.Text, out _SendValue);
                decimal.TryParse(lblremind.Text, out _StayValue);
               // decimal.TryParse(txtInability.Text, out _Inability);
                clsBoxShift.EndValue = _EndValue;                
                clsBoxShift.ToMain = _SendValue;
               
                if (MessageBox.Show(" هل انت متأكد من أغلاق الشيفت ؟؟ سيتم ارسال مبلغ   " + _SendValue + " ريال عماني", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Acual= AcualValueBox("Close");
                    clsBoxShift.CalculateShiftValues(_EndValue, _SendValue, Acual);
                    string bodyEmail;
                    bodyEmail = FullBodyEmail();

                    clsBoxShift.CloseShift(_remark);
                    User.CurrentUserShiftID = 0;
                    User.CurrentUserBoxID = 0;
                    string msg;
                    msg = "End Shift :" + _EndValue + "/ The Send to Casher:" + _SendValue + " ;";

                    MessageBox.Show("تم غلق الدرج بنجاح");

                    //SendSMS(msg);
                    string recipientEmail = ConfigurationManager.AppSettings["Recipient_Email"];
                    string subject = "بيانات من البرنامج فرع " + Connection.NameBranch ;
                    
                    EmailSender.SendEmail(recipientEmail,subject , bodyEmail);

                }
                else
                    return;

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            this.Close();
        }
        String FullBodyEmail()
        {
            Order clsOrder = new Order();
            DataTable dt = clsOrder.GetShiftAmountbyShift(User.CurrentUserShiftID);
            string allSales  ="";
            string visaSales = "";
            string bankSales = "";
            string expnsesSales = "";
            string cashSales = "";
            string aqculeValueWrite = "";
            string markStart = "";
            string markEnding = "";

            if (dt != null && dt.Rows.Count > 0)
            {
                allSales = dt.Rows[0]["مبيعات الشيفت"].ToString();
                Console.WriteLine($"مبيعات الشيفت: {allSales}");
                visaSales = dt.Rows[0]["مبيعات الفيزا"].ToString();
                bankSales = dt.Rows[0]["الإيداع البنكي"].ToString(); 
                expnsesSales = dt.Rows[0]["مصروفات الشيفت"].ToString();
                aqculeValueWrite = dt.Rows[0]["القيمة الفعلية لفتح الدرج"].ToString();
                markStart = dt.Rows[0]["ملاحظات بداية الشيفت"].ToString();
                markEnding = dt.Rows[0]["ملاحظات نهاية الشيفت"].ToString();
            }
            cashSales = clsOrder.GetCashInSheft(User.CurrentUserShiftID).ToString();
            string body = "هذه هي البيانات التي تم إرسالها من البرنامج " + Connection.NameBranch + " :\n\n";
            body += "اسم المستخدم:  " + User.CurrentUser + " \n";
            body += "رقم الشيفت : " + User.CurrentUserShiftID + "\n";
            body += "  تاريخ بداية الشيفت: " + clsBoxShift.StartDate.ToString("yyyy-MM-dd HH:mm:ss") + "\n";
            body += "  تاريخ نهاية الشيفت: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n";
            body += "  القيمة المسلمة: " + _SendValue + "\n";
            body += "  قيمة بداية الشيفت: " + aqculeValueWrite + "\n";
            body += "  ملاحظات  بداية الشيفت: " + markStart + "\n";
            body += "  قيمة نهاية الشيفت: " + clsBoxShift.CloseActualValue + "\n";
            body += "  ملاحظات نهاية الشيفت: " + _remark + "\n";
            body += "  اجمالي مبيعات الشيفت: " + allSales + "\n";
            body += "  مبيعات الشيفت النقدية: " + cashSales + "\n";
            body += "  مبيعات الشيفت بالفيزا: " + visaSales + "\n";
            body += "  مبيعات الشيفت الايداع البنكي: " + bankSales + "\n";
            body += "  اجمالي مصروفات الشيفت: " + expnsesSales + "\n";


            return body;
        }
        public decimal _remand;
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                lblInability.Enabled = true;
                txtInability.Enabled = true;
                decimal.TryParse(lblremind.Text, out _remand);
            }
            else
            {
                lblInability.Enabled = false;
                txtInability.Enabled = false;
                // decimal.TryParse(lblremind.Text, out _remand);
                txtInability.Text = 0.ToString();
            }
        }
        private void txtInability_TextChanged(object sender, EventArgs e)
        {
            decimal _Inablity;

            decimal.TryParse(txtInability.Text, out _Inablity);
            if (_remand >= _Inablity)
            {
                lblremind.Text = (_remand - _Inablity).ToString();

            }
            else
            {
                MessageBox.Show("العجز اكبر من القيمة المتبقية ، تاكد من قيمة الدرج من فضلك", "تنبية", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                //  lblremind.Text = _remand.ToString();
                txtInability.Text = "0";

                txtInability.SelectAll();
                txtInability.Focus();
            }
        }
        private void txtInability_KeyPress(object sender, KeyPressEventArgs e)
        {
            char sp = Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            if (! char.IsDigit(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != sp)
            {
                e.Handled = true;
            }

        }
        public decimal AcualValueBox(string StateBox)
        {
            RecordAcualAmount frm = new RecordAcualAmount();
            frm.State = StateBox;
            frm.ShowDialog();
            _remark= frm.Remark ;
            return frm.AcaulValue;
        }

        private void lblInability_Click(object sender, EventArgs e)
        {

        }
    }
}
