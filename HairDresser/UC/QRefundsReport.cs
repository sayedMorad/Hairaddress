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
    public partial class QRefundsReport : UserControl
    {
        public DataTable LoadData;
        int SheftID = 0;  // نوع الاشتراك من ذهبي فضي  ....
        //int StateUnitsID = 0; // حالة الوحدة من متاحة مشغولة 
        int userID = 0;
        Boolean isLoaded = false;

        public QRefundsReport()
        {
            InitializeComponent();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Dispose();

        }

        private void LoadStatePart()
        {

            BoxShift clsSheft = new BoxShift();
            DataTable dt = clsSheft.GetAllCasherShift();

            cboShiftsUser.DataSource = dt;

            cboShiftsUser.DisplayMember = "Bst_Id".ToString();
            cboShiftsUser.ValueMember = "Bst_Id";
            DataRow dr = dt.NewRow();
            dr.ItemArray = new object[] { 0 };
            dt.Rows.InsertAt(dr, 0);
            this.cboShiftsUser.SelectedIndex = 0;

        }

        private void LoadCustmerData()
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

            Return clsReturn = new Return();
            LoadData = clsReturn.GetQauryReturns(dtStartDate.Value,dtEndDate.Value,userID, SheftID);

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
            int value_index = LoadData.Columns["القيمة"].Ordinal; //قيمة الاشتراكات"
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

            int.TryParse(cboUsers.SelectedValue.ToString(), out userID);
            int.TryParse(cboShiftsUser.SelectedValue.ToString(), out SheftID);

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
            LoadStatePart();
            isLoaded = true;

        }

        private void cboTypeUnits_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoaded == false) return;
            imgLoading.Visible = true;

            int.TryParse(cboUsers.SelectedValue.ToString(), out userID);

            Thread th = new Thread(LoadRequestedData);
            th.Start(this);

        }

        private void cboStateUnits_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoaded == false) return;
            imgLoading.Visible = true;

            int.TryParse(cboShiftsUser.SelectedValue.ToString(), out SheftID);
            if (cboShiftsUser.SelectedIndex == 0) lblSheft.Text = "جميع الشيفتات:"; 
            else lblSheft.Text=" : شيفت رقم " + SheftID;
            Thread th = new Thread(LoadRequestedData);
            th.Start(this);

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
