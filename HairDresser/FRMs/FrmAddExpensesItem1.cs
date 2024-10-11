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
    public partial class FrmAddExpensesItem1 : Form
    {
        Classes.Expenses clsExpenses = new Classes.Expenses();

        public FrmAddExpensesItem1()
        {
            InitializeComponent();
        }
        void cleartxt()
        {
            
            txtnameE.Clear();
            textBox1.Clear();
            txtID.Clear();
            txtnameE.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int noAcc;
            int.TryParse(textBox1.Text, out noAcc);
           
            clsExpenses.nameA = txtnameE.Text;
            clsExpenses.NoAcount = noAcc;
            if (clsExpenses.AddItemExp())
            {
                cleartxt();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
