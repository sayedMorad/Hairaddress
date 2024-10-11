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
    public partial class QureyReportDepoditBank : UserControl
    {
        public DataTable LoadData;
        int CustmerID = 0;
        Boolean isLoaded = false;
        int UserID = 0;

        public QureyReportDepoditBank()
        {
            InitializeComponent();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Dispose();

        }

        private void LoadCustmerData()
        {

            Customer clsProduct = new Customer();
            DataTable dt = clsProduct.GetAll();

            cboCustmer.DataSource = dt;
            cboCustmer.DisplayMember = "اسم العميل";
            cboCustmer.ValueMember = "رقم العميل";
            DataRow dr = dt.NewRow();
            dr.ItemArray = new object[] { 0, "جميع العملاء" };
            dt.Rows.InsertAt(dr, 0);
            this.cboCustmer.SelectedIndex = 0;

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

            Payment clsQuary = new Payment();
            LoadData = clsQuary.GetQueryDepoditBank(dtStartDate.Value, dtEndDate.Value, CustmerID,UserID);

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
            int value_index = LoadData.Columns["القيمة"].Ordinal;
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

            imgLoading.Visible = true;

            int.TryParse(cboCustmer.SelectedValue.ToString(), out CustmerID);
            int.TryParse(cboCustmer.SelectedValue.ToString(), out UserID);
            Thread th = new Thread(LoadRequestedData);
            th.Start(this);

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


        private void cboTransactionType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            btnLoad_Click(sender, e);
        }

        private void cboTransactionType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ucSalesByDate_Load(object sender, EventArgs e)
        {
            LoadCustmerData();
            LoaduserData();
            isLoaded = true;
        }

        private void cboCustmer_SelectedIndexChanged(object sender, EventArgs e)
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
            int.TryParse(cboUsers.SelectedValue.ToString(), out UserID);
            Thread th = new Thread(LoadRequestedData);
            th.Start(this);
        }
    }
}
