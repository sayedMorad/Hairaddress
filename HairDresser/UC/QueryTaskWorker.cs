using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using HairDresser.Classes;
using HairDresser.Services;

namespace HairDresser.UC
{
    public partial class QueryTaskWorker : UserControl, ILoadable
    {
        public DataTable LoadData;
        private int WorkerID = 0;
        private bool isLoaded = false;
        private readonly WorkerService _workerService;

        public QueryTaskWorker()
        {
            InitializeComponent();
            SqlConnection connectionDb = new SqlConnection(Connection.connection_string);
            _workerService = new WorkerService(connectionDb);
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void LoadWorkerData()
        {
            DataTable workersDataTable = _workerService.GetAllWorkers();
            cboWorker.DataSource = workersDataTable;
            cboWorker.DisplayMember = "الأسم";
            cboWorker.ValueMember = "الكود";
            DataRow allWorkersRow = workersDataTable.NewRow();
            allWorkersRow.ItemArray = new object[] { 0, "جميع العمال" };
            workersDataTable.Rows.InsertAt(allWorkersRow, 0);
            cboWorker.SelectedIndex = 0;
        }

        public async Task LoadRequestedDataAsync()
        {
            try
            {
                DateTime startMon;
                DateTime endMon;
                if (chbx_dateChange.Checked)
                {
                    startMon = dtStartDate.Value;
                    endMon = dtEndDate.Value;
                }
                else
                {
                    int y = 0, m = 0;
                    this.Invoke(new MethodInvoker(delegate ()
                    {
                        m = cbo_months.SelectedIndex + 1;
                        int.TryParse(cbo_years.SelectedValue.ToString(), out y);
                    }));

                    startMon = new DateTime(y, m, 1);
                    endMon = new DateTime(y, m, DateTime.DaysInMonth(y, m));
                }
                LoadData = await Task.Run(() => _workerService.CounterTaskWorker(startMon, endMon, WorkerID,!checkBox1.Checked));
                dgv_Data.Invoke((MethodInvoker)(() => dgv_Data.DataSource = LoadData));
                CalcTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private async void btnLoad_Click(object sender, EventArgs e)
        {
            imgLoading.Visible = true;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                int.TryParse(cboWorker.SelectedValue.ToString(), out WorkerID);
                await LoadRequestedDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                imgLoading.Visible = false;
                Cursor.Current = Cursors.Default;
            }
        }

        private async void SendToExcel()
        {
            try
            {
                Excel excel = new Excel();
                await Task.Run(() => excel.ToExcel(dgv_Data.DataSource, 0));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Invoke((MethodInvoker)delegate
                {
                    imgLoading.Visible = false;
                });
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            imgLoading.Visible = true;
            Task.Run(() => SendToExcel());
        }

        private void dgv_Data_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            SetDataGridViewAutoSizeMode(dgv_Data);
        }

        private void SetDataGridViewAutoSizeMode(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void cboTransactionType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            btnLoad_Click(sender, e);
        }

        private void ucSalesByDate_Load(object sender, EventArgs e)
        {
            LoadWorkerData();
            isLoaded = true;
            FillCombobox();
        }

        private void cboWorker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;
            imgLoading.Visible = true;
            int.TryParse(cboWorker.SelectedValue.ToString(), out WorkerID);
            Task.Run(() => LoadRequestedDataAsync());
        }

        private void FillCombobox()
        {
            cbo_months.DataSource = CultureInfo.InvariantCulture.DateTimeFormat.MonthNames.Take(12).ToList();
            cbo_months.SelectedIndex = DateTime.Now.Month - 1;

            cbo_years.DataSource = Enumerable.Range(2018, DateTime.Now.Year - 2018 + 1).ToList();
            cbo_years.SelectedItem = DateTime.Now.Year;
        }

        private void chbx_dateChange_CheckedChanged(object sender, EventArgs e)
        {
            dtEndDate.Enabled = chbx_dateChange.Checked;
            dtStartDate.Enabled = chbx_dateChange.Checked;
            //dgv_Data.DataSource = null;
        }

        private void CalcTotal()
        {
            if (LoadData == null)
            {
                MessageBox.Show("LoadData is not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!LoadData.Columns.Contains("TotalQuantity"))
            {
                MessageBox.Show("Column 'عدد الخدمات المنفذه' not found in the data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal sum = 0;
            int valueIndex = LoadData.Columns["TotalQuantity"].Ordinal;
            foreach (DataGridViewRow row in dgv_Data.Rows)
            {
                if (row.Cells[valueIndex].Value != null && decimal.TryParse(row.Cells[valueIndex].Value.ToString(), out decimal value))
                {
                    sum += value;
                }
            }
            lblNo.Text = dgv_Data.Rows.Count.ToString();
            lblValue.Text = sum.ToString();
        }

        private void cbo_months_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_MouseHover(object sender, EventArgs e)
        {
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(checkBox1, "عند تفعيل هذا الخيار، سيتم حساب الخدمات بتاريخ شراء الخدمة ،وعدم تفعيله سيتم حساب الخدمات من تاريخ تنفيذها او تسجيلها للعامل .");
        }
    }
}