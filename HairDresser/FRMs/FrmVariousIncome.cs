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
    public partial class FrmVariousIncome : Form
    {
        public FrmVariousIncome()
        {
            InitializeComponent();
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_value_KeyPress(object sender, KeyPressEventArgs e)
        {
            char sp = Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != sp)
            {
                e.Handled = true;
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if(txt_value.Text != string.Empty && txtDescription.Text!= string.Empty)
            {
                Classes.variousIncome clsIncome = new Classes.variousIncome();
                clsIncome._Description = txtDescription.Text;
                decimal val;
                decimal.TryParse(txt_value.Text, out val);
                clsIncome._Value = val;
                if (clsIncome.Add())
                {
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("القيمة او الوصف غير مكتمل ","تنبيه",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }


        }
    }
}
