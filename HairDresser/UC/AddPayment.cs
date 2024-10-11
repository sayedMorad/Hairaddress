using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HairDresser.UC
{
    public partial class AddPayment : UserControl
    {
        public AddPayment()
        {
            InitializeComponent();
        }
        Classes.Customer clsCustmer = new Classes.Customer();
        public int Idcust { get; set; }
        private void button2_Click(object sender, EventArgs e)
        {
            clsCustmer.Remark = txtRemark.Text;
            clsCustmer.IdCustmer = Idcust;
            clsCustmer.datePayment = dateTimePicker1.Value.ToShortDateString();
            decimal amout;
            decimal.TryParse(txtPayment.Text, out amout);
            clsCustmer.Amount = amout;
           if(clsCustmer.AddPayment())
            {
                MessageBox.Show("The Add is Successfully !!");
                txtBalance.Clear();
                txtCode.Clear();
                txtPayment.Clear();
                txtRemark.Clear();
            }
        }
    }
}
