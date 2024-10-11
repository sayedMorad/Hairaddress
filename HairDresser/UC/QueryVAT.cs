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
    public partial class QueryVAT : UserControl
    {
        public DataTable LoadData;
        int userID = 0;
        Boolean isLoaded = false;
        public QueryVAT()
        {
            InitializeComponent();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Dispose();

        }

        private void LoadWorkerData()
        {

            HairDresser.Classes.User clsWorker = new HairDresser.Classes.User();
            DataTable dt = clsWorker.GetAll();

            cboWorker.DataSource = dt;
            cboWorker.DisplayMember = "الاسم";
            cboWorker.ValueMember = "الرقم";
            DataRow dr = dt.NewRow();
            dr.ItemArray = new object[] { 0, "جميع المستخدمين" };
            dt.Rows.InsertAt(dr, 0);
            this.cboWorker.SelectedIndex = 0;

        }

        private void LoadRequestedData(object obj)
        {
            Control ctrl = (Control)obj;

            TaxVAT clsVat = new TaxVAT();
            LoadData = clsVat.Getquary(dtStartDate.Value, dtEndDate.Value, userID);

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
            int value_index = LoadData.Columns["الضريبة"].Ordinal ;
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

                int.TryParse(cboWorker.SelectedValue.ToString(), out userID);

                Thread th = new Thread(LoadRequestedData);
                th.Start(this);

            }
            catch
            {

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


        private void cboTransactionType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            btnLoad_Click(sender, e);
        }

        private void cboTransactionType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ucSalesByDate_Load(object sender, EventArgs e)
        {
            LoadWorkerData();
            isLoaded = true;
        }

        private void cboWorker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoaded == false) return;
            imgLoading.Visible = true;

            int.TryParse(cboWorker.SelectedValue.ToString(), out userID);

            Thread th = new Thread(LoadRequestedData);
            th.Start(this);

        }
    }
}
