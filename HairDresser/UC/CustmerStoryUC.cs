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
    public partial class CustmerStoryUC : UserControl
    {
        public CustmerStoryUC()
        {
            InitializeComponent();
        }
        public int IdCustmer { get; set; }
        public string NameCustmer { get; set; }
        Classes.Customer clsCustmer = new Classes.Customer();
        Classes.Order clsOrder = new Classes.Order();
        Classes.FreeServecs clsFree = new Classes.FreeServecs();
        Classes.Partnership clsPart = new Classes.Partnership();
        MainDataCustmer MainUc = new MainDataCustmer();
        void fill()
        {
         

        }

        private void CustmerStoryUC_Load(object sender, EventArgs e)
        {
            fill();
            button6_Click(sender, e);
        }

           
        private void button2_Click(object sender, EventArgs e)
        {
           // DataTable dt = clsOrder.GetAllOrder(dTP_From.Value, dTP_To.Value, IdCustmer);
            //dGV_SalesCustmer.DataSource = dt;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            UC.PersonData person = new PersonData();
            person.Custmer = IdCustmer;         
            pnlMain.Controls.Add(person);
            person.BringToFront();
            MainUc.SendToBack();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlMain.Controls.Add(MainUc);
            MainUc.BringToFront();
            MainUc.LoadData = clsOrder.getDetailsOrderByCustmer(IdCustmer);
            MainUc.DataGridLoad.DataSource = MainUc.LoadData;

        }

        private void btnPaymentCustmer_Click(object sender, EventArgs e)
        {
            pnlMain.Controls.Add(MainUc);
            MainUc.BringToFront();
            MainUc.LoadData = clsCustmer.GetPayment(IdCustmer);
            MainUc.DataGridLoad.DataSource = MainUc.LoadData;

        }

        private void btnPayBefor_Click(object sender, EventArgs e)
        {
            pnlMain.Controls.Add(MainUc);
            MainUc.BringToFront();
            MainUc.LoadData = clsCustmer.GetOrderBeforePayed(IdCustmer);
            MainUc.DataGridLoad.DataSource = MainUc.LoadData;
        }

        private void btnFreeService_Click(object sender, EventArgs e)
        {
            pnlMain.Controls.Add(MainUc);
            MainUc.BringToFront();
            MainUc.LoadData = clsCustmer.GetFreeServiceByCustmer(IdCustmer);
            MainUc.DataGridLoad.DataSource = MainUc.LoadData;

        }

        private void btnPartnership_Click(object sender, EventArgs e)
        {
            pnlMain.Controls.Add(MainUc);
            MainUc.BringToFront();
            MainUc.LoadData = clsPart.GetPartnershipByCustmer(IdCustmer);
            MainUc.DataGridLoad.DataSource = MainUc.LoadData;

        }

        private void btnAccountCustmer_Click(object sender, EventArgs e)
        {
            pnlMain.Controls.Add(MainUc);
            MainUc.BringToFront();
            MainUc.LoadData = clsCustmer.GetAccountCustmer(IdCustmer);
            MainUc.DataGridLoad.DataSource = MainUc.LoadData;


        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            UC.AddPayment PayUc= new AddPayment();
            PayUc.Idcust = IdCustmer;
            PayUc.txtName.Text = NameCustmer;
            pnlMain.Controls.Add(PayUc);
            PayUc.BringToFront();
            
        }
    }
}
