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
    public partial class QureyReportShift : UserControl
    {
        public DataTable LoadData;
        int UserID = 0;
        Boolean isLoaded = false;
        public QureyReportShift()
        {
            InitializeComponent();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Dispose();

        }
        User clsUser = new User();
        private void LoadUserData()
        {

            
            DataTable dt = clsUser.GetAll();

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

            
            LoadData = clsUser.GetQueryShiftsReport(dtStartDate.Value, dtEndDate.Value, UserID);

            ctrl.Invoke((MethodInvoker)delegate
            {
                dgv_Data.DataSource = LoadData;
                dgv_Data.Columns[0].Visible = false;
                dgv_Data.Columns[2].Visible = false;
                dgv_Data.Columns[17].Visible = false;
                dgv_Data.Columns[18].Visible = false;
                imgLoading.Visible = false;
                CalcTotal();
            });



        }
        void CalcTotal()
        {
           // int _No = 0;
            decimal _sum = 0;
            int value_index = LoadData.Columns["القيمة المسلمة"].Ordinal;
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

           int.TryParse(cboUsers.SelectedValue.ToString(), out UserID);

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
            LoadUserData();
            isLoaded = true;
        }

        private void cboSeller_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoaded == false) return;
            imgLoading.Visible = true;

            int.TryParse(cboUsers.SelectedValue.ToString(), out UserID);

            Thread th = new Thread(LoadRequestedData);
            th.Start(this);

        }
    }
}
