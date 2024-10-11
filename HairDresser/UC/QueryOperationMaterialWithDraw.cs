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
using HairDresser.Services;

namespace UserControls
{
    public partial class QueryOperationMaterialWithDraw : UserControl
    {
        public DataTable LoadData;
        int WorkerID = 0;
        int ProductID = 0;
        Boolean isLoaded = false;
        public QueryOperationMaterialWithDraw()
        {
            InitializeComponent();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Dispose();

        }

        private  void LoadSUpplierData()
        {

            WorkerService clsWorker = new WorkerService(User.CurrentSqlConn);
            DataTable dt =  clsWorker.GetAllWorkers();

            cboSupplier.DataSource = dt;
            cboSupplier.DisplayMember = "الأسم";
            cboSupplier.ValueMember = "الكود";
            DataRow dr = dt.NewRow();
            dr.ItemArray = new object[] { 0, "جميع العاملين" };
            dt.Rows.InsertAt(dr, 0);
            this.cboSupplier.SelectedIndex = 0;

        }
        private void LoadProductsData()
        {

            Products clsProducts= new Products();
            DataTable dt = clsProducts.GetProductsOnly();

            cboProducts.DataSource = dt;
            cboProducts.DisplayMember = "اسم الخدمة";
            cboProducts.ValueMember = "Code Product";
            DataRow dr = dt.NewRow();
            dr.ItemArray = new object[] { 0, "جميع المنتجات" };
            dt.Rows.InsertAt(dr, 0);
            this.cboProducts.SelectedIndex = 0;

        }

        private void LoadRequestedData(object obj)
        {
            Control ctrl = (Control)obj;

            QueryAll clsQuary = new QueryAll();
            LoadData = clsQuary.GetOperatMaterialWithdraw(dtStartDate.Value, dtEndDate.Value, WorkerID,ProductID);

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
            int value_index = LoadData.Columns["الكمية المنصرفة"].Ordinal ;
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

            int.TryParse(cboSupplier.SelectedValue.ToString(), out WorkerID);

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
            LoadSUpplierData();
            LoadProductsData();
            isLoaded = true;
        }

        private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoaded == false) return;
            imgLoading.Visible = true;

            int.TryParse(cboSupplier.SelectedValue.ToString(), out WorkerID);

            Thread th = new Thread(LoadRequestedData);
            th.Start(this);

        }

        private void cboProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoaded == false) return;
            imgLoading.Visible = true;

            int.TryParse(cboProducts.SelectedValue.ToString(), out ProductID);

            Thread th = new Thread(LoadRequestedData);
            th.Start(this);
        }

      
    }
}
