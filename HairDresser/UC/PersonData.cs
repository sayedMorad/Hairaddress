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
    public partial class PersonData : UserControl
    {
        public PersonData()
        {
            InitializeComponent();
        }
        public int Custmer { set; get; }
        Classes.Customer clsCustmer = new Classes.Customer();
        void fill()
        {
            try
            {
                lblCode.Text = Custmer.ToString();
                clsCustmer.GetRecord(Custmer);
                lblName.Text = clsCustmer.Name;
                lblPhone.Text = clsCustmer.Phone;
                lblEmail.Text = clsCustmer.Email;
                lblAddress.Text = clsCustmer.Address;
                //dGV_SalesCustmer.DataSource = clsCustmer.GetOrderCustmer(Order);
                //dGV_FreeServiecForCustmer.DataSource = clsFree.GetAllFreeServes(Order, 0);
                DataTable data = clsCustmer.GetTypePartner(Custmer);
                bool _any = data.AsEnumerable().Any(a => a.Field<int>("Part_IdCustmer") == Custmer);
                if (_any)
                {
                    lblPartType.Text = data.Rows[0][3].ToString();
                    lblDatePart.Text = data.Rows[0][1].ToString();
                }
                else
                {
                    lblPartType.Text = "غير مشترك";
                    lblDatePart.Text = "لا يوجد";
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            

        }

        private void PersonData_Load(object sender, EventArgs e)
        {
            fill();
        }
       
        
    }

}
