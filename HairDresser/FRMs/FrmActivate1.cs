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
    public partial class FrmActivate1 : Form
    {
        public FrmActivate1()
        {
            InitializeComponent();
        }

        private void ActavationFrm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Properties.Settings.Default.Actavation == false)
            {
                Application.Exit();
            }
            else
            {
                this.Close();
            }
        }

        private void txtPw_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnActive_Click(object sender, EventArgs e)
        {
            if (txt1.Text == "KeT2" && txt2.Text == "MU7R" && txt3.Text == "63hT" && txt4.Text == "CHpW" && txt5.Text == "5Rti" && txt6.Text == "1Rm2")
            {
                Properties.Settings.Default.Actavation = true;
                Properties.Settings.Default.Save();
                this.Dispose();
                mainForm.GetFrmProjects.btnActivity.Enabled = false;

            }
            else
            {
                MessageBox.Show("كود التفعيل غير صحيح ، ان لم تكن تملك كود تفعيل صحيح فاتصل بالشركة", "تنبية", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt1.Focus();
                txt1.SelectAll();
            }
        }

        private void txt1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txt1.Text.Length == 4)
            {
                txt2.Focus();
            }
        }

        private void ActavationFrm_Load(object sender, EventArgs e)
        {
            txt1.Focus();
        }

        private void txt2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txt2.Text.Length == 4)
            {
                txt3.Focus();
            }
        }

        private void txt3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txt3.Text.Length == 4)
            {
                txt4.Focus();
            }
        }

        private void txt4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txt4.Text.Length == 4)
            {
                txt5.Focus();
            }
        }

        private void txt5_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txt5.Text.Length == 4)
            {
                txt6.Focus();
            }
        }

        private void txt6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txt6.Text.Length == 4)
            {
                btnActive.Focus();
            }
        }
    }
}
