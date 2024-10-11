using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using HairDresser;

namespace HairDresser.FRMs
{
    public partial class ExpensesOLM1 : Form
    {
        //UC.ucAddExpenses addExpenses = new UC.ucAddExpenses();
        UC.ExpGrid Grid = new UC.ExpGrid();
        Classes.Expenses clsExpns = new Classes.Expenses();
      //  UC.PaymentUc payment = new UC.PaymentUc();
        //Classes.Reports clsReport = new Classes.Reports();
        // DataTable LoadData = new DataTable();

        public ExpensesOLM1()
        {
            Thread.CurrentThread.CurrentUICulture
               = new System.Globalization.CultureInfo(Properties.Settings.Default.Lang);

            InitializeComponent();
        }
        UC.ucAddExpenses addExp = new UC.ucAddExpenses();
        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmExpenses_Load(object sender, EventArgs e)
        {
            this.Controls.Add(Grid);
            Grid.Dock = DockStyle.Fill;
            Grid.BringToFront();
            Grid.Visible = true;
            btn_Back.Visible = false;
        }

        private void butExpenses_Click(object sender, EventArgs e)
        {
            this.Controls.Add(addExp);
            addExp.Dock = DockStyle.Fill;
            addExp.BringToFront();
            addExp.Visible = true;
            btn_Back.Visible = true;
        }

        private  void btnLoad_Click(object sender, EventArgs e)
        {
            Grid.FormName = UC.ExpGrid.TargetName.Expenses;
               Grid.LoadRequestedDataAsync();
            //await Task.Run(() => Grid.RefreshData());
            btnPrint.Enabled = true;
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            //this.Controls.Add(payment);
            //payment.Dock = DockStyle.Fill;
            //payment.BringToFront();
            //payment.Visible = true;
            btn_Back.Visible = true;
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            this.Controls.Add(Grid);
            Grid.Dock = DockStyle.Fill;
            Grid.BringToFront();
            Grid.Visible = true;
            btn_Back.Visible = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            FrmAddExpensesItem1 frm = new FrmAddExpensesItem1();
            frm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FRMs.FrmExpensesMonthly frm = new FrmExpensesMonthly();
            frm.ShowDialog();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                
                dsReportC DsExpResours = new dsReportC();
               
                foreach (DataRow dr in Grid.LoadData.Rows)
                {
                    DsExpResours.Tables["TExpenses"].ImportRow(dr);
                }
              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }
    }
}
