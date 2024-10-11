using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using System.Threading;
using HairDresser.Classes;


namespace UserControls
{
    public partial class QureyReportSales : UserControl
    {
        public DataTable LoadData;
        int ProductID = 0;  //  ....
        int CustmerID = 0; // To Get Order
        Boolean isLoaded = false;
        int userID =0;

        public QureyReportSales()
        {
            InitializeComponent();
            //CreateDT();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Dispose();

        }
       
        private void LoadCustmerData()
        {
             Customer clsCustmer = new Customer();
             DataTable dt = clsCustmer.GetAll();
            cboCustmer.DataSource = dt;
            cboCustmer.DisplayMember = "اسم العميل";
            cboCustmer.ValueMember = "رقم العميل";
            DataRow dr = dt.NewRow();
            dr.ItemArray = new object[] { 0, "جميع العملاء" };
            dt.Rows.InsertAt(dr, 0);
            this.cboCustmer.SelectedIndex = 0; 
        }

        private void LoadProductsData()
        {   
            //انواع المبيعات (المدفوع مسبقاو المدفوع بالفيزا ، النقدى)
            Products clsProducts = new Products();
            DataTable dt= clsProducts.GetAll();
            cboProducts.DataSource = dt;
            cboProducts.DisplayMember = "اسم الخدمة";
            cboProducts.ValueMember = "Code Product";
            DataRow dr = dt.NewRow();
            dr.ItemArray = new object[] { 0, "جميع الخدمات" };
                        dt.Rows.InsertAt(dr, 0);
            this.cboProducts.SelectedIndex = 0;
        }
        private void LoaduserData()
        {
            User clsuser = new User();
            DataTable dt = clsuser.GetAll();
            cboUsers.DataSource = dt;
            cboUsers.DisplayMember = "الاسم";
            cboUsers.ValueMember = "الرقم";
            DataRow dr = dt.NewRow();
            dr.ItemArray = new object[] { 0, "جميع المستخدمين" };
            dt.Rows.InsertAt(dr, 0);
            this.cboUsers.SelectedIndex = 0;
        }

        private void LoadRequestedData(object obj)
        {
            Control ctrl = (Control)obj;
            Reports  clsReports = new Reports();
            LoadData = clsReports.GetQuerySales(dtStartDate.Value, dtEndDate.Value, CustmerID, ProductID,userID);

            ctrl.Invoke((MethodInvoker)delegate
            { 
                dgv_Data.DataSource = LoadData;
                imgLoading.Visible = false;
                CalcTotal();
            });
        }
        void CalcTotal()
        {
            int _No = 0;
            decimal _sum = 0;
            if (LoadData == null) return;
            int value_index = LoadData.Columns["القيمة"].Ordinal; //قيمة المبيعات"
            for (int i = 0; i < dgv_Data.Rows.Count; i++)
            {
                decimal value = 0;
                decimal.TryParse(dgv_Data.Rows[i].Cells[value_index].Value.ToString(), out value);
                _sum = _sum + value;
            }
            lblNo.Text = dgv_Data.Rows.Count.ToString();
            lblValue.Text = _sum.ToString();

        }
        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                imgLoading.Visible = true;
                int.TryParse(cboProducts.SelectedValue.ToString(), out ProductID);
                int.TryParse(cboCustmer.SelectedValue.ToString(), out CustmerID);
                int.TryParse(cboUsers.SelectedValue.ToString(), out userID);
                Thread th = new Thread(LoadRequestedData);
                th.Start(this);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }        
        }
        private void SendToExcel()
        {

            Excel excel = new Excel();
            excel.ToExcel(dgv_Data.DataSource, 0);
            this.Invoke((MethodInvoker)delegate
            {
                imgLoading.Visible = false;
            });
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            imgLoading.Visible = true;
            Thread th = new Thread(SendToExcel);
            th.Start();

        }

        private void dgv_Data_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            foreach (DataGridViewColumn col in dgv_Data.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            }
        }

        private void ucSalesByDate_Load(object sender, EventArgs e)
        {
            LoadCustmerData();
            LoadProductsData();
            LoaduserData();
            isLoaded = true;

        }

        private void cboTypeUnits_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoaded == false) return;
            imgLoading.Visible = true;

            int.TryParse(cboProducts.SelectedValue.ToString(), out ProductID);

            Thread th = new Thread(LoadRequestedData);
            th.Start(this);

        }

        private void cboStateUnits_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoaded == false) return;
            imgLoading.Visible = true;

            int.TryParse(cboCustmer.SelectedValue.ToString(), out CustmerID);

            Thread th = new Thread(LoadRequestedData);
            th.Start(this);

        }


        private void cboUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoaded == false) return;
            imgLoading.Visible = true;

            int.TryParse(cboUsers.SelectedValue.ToString(), out userID);

            Thread th = new Thread(LoadRequestedData);
            th.Start(this);
        }
    }
}
