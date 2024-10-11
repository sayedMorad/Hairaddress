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

namespace HairDresser.FRMs
{
    public partial class RecordAcualAmount : Form
    {
        public RecordAcualAmount()
        {
            InitializeComponent();
        }
        public string State { get; set; }
        public string Remark { get; set; }
        public decimal AcaulValue;
        decimal Inbility;
        private void button1_Click(object sender, EventArgs e)
        {
            Classes.Box clsBox = new Classes.Box();
            clsBox.GetRecord(User.CurrentUserBoxID);
            //MessageBox.Show(clsBox.Value.ToString());
            decimal.TryParse(txtValue.Text, out AcaulValue);
            Inbility = AcaulValue - clsBox.Value;
            Classes.InabilitySheft clsInability = new InabilitySheft();
            clsInability.Amount = Convert.ToDouble(Inbility);
            clsInability.DateInbaility = DateTime.Now.ToShortDateString();
            Remark = txtMark.Text;
            clsInability.Remark =Remark;
            clsInability.SheftID = User.CurrentUserShiftID;
            clsInability.userId = User.CurrentUserID;
            clsInability.AcualValue = AcaulValue;
            if (State == "Open")
            {
                
                this.Close();

            }else if (State== "Close")
            {
                if (clsInability.Add())
                {
                    this.Close();
                }
            }
            
        }

        private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            char sp = Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            if( !char.IsDigit(e.KeyChar) &&  e.KeyChar!= (char)8 && e.KeyChar != sp)
            {
                e.Handled=true;
            }
        }
    }
}
