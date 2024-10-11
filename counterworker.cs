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
using System.Threading.Tasks;

namespace UserControls
{
    public partial class QuaryCounterWorker : UserControl
    {
        public DataTable LoadData;
        private int _workerID;
        private bool _isLoaded;
        private int _year;
        private readonly WorkerService _workerService;

        public QuaryCounterWorker()
        {
            InitializeComponent();
            _workerService = new WorkerService(User.CurrentSqlConn);
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Dispose();

        }

        private async void LoadSUpplierData()
        {
            var dt = await Task.Run(() => _workerService.GetAllWorkers());
            cboworker.DataSource = dt;
            cboworker.DisplayMember = "الأسم";
            cboworker.ValueMember = "الكود";

            var dr = dt.NewRow();
            dr.ItemArray = new object[] { 0, "جميع العاملين" };
            dt.Rows.InsertAt(dr, 0);
            cboworker.SelectedIndex = 0;

            LoadComboBox();
        }
        private void LoadComboBox()
        {
            var currentYear = DateTime.Now.Year;
            const int yearRange = 50;
            for (int i = 2015; i < currentYear + yearRange; i++)
            {
                comboBox1.Items.Add(i);
            }
            comboBox1.SelectedIndex = currentYear - 2015;
        }

        private async Task LoadRequestedDataAsync()
        {
            imgLoading.Visible = true;

            var clsQuery = new QueryAll();
            LoadData = await Task.Run(() => clsQuery.GetTasksWorkerMonthly(_year, _workerID));

            dgv_Data.Invoke((MethodInvoker)delegate
            {
                dgv_Data.DataSource = LoadData;
                imgLoading.Visible = false;
                //CalculateTotal();
            });
        }

        private void CalculateTotal()
        {
            //if (!LoadData.Columns.Contains("Total_Amount"))
            //{
            //    MessageBox.Show("The column 'Total_Amount' does not exist in the data.", "Column Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            //decimal sum = 0;
            //int valueIndex = LoadData.Columns["Total_Amount"].Ordinal;

            //foreach (DataGridViewRow row in dgv_Data.Rows)
            //{
            //    if (decimal.TryParse(row.Cells[valueIndex].Value?.ToString(), out decimal value))
            //    {
            //        sum += value;
            //    }
            //}

            //lblNo.Text = dgv_Data.Rows.Count.ToString();
            //lblValue.Text = sum.ToString();

            decimal _sum = 0;
            int valueIndex = -1; // قيمة افتراضية تشير إلى أن العمود غير موجود

            if (LoadData.Columns.Contains("Total_Amount"))
            {
                valueIndex = LoadData.Columns["Total_Amount"].Ordinal;
            }
            else
            {
                // التعامل مع الحالة عندما لا يكون العمود موجودًا
                MessageBox.Show("The column 'Total_Amount' does not exist in the data.", "Column Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // يمكنك الآن استخدام valueIndex بأمان
            if (valueIndex != -1)
            {
                for (int i = 0; i < dgv_Data.Rows.Count; i++)
                {
                    decimal value = 0;
                    decimal.TryParse(dgv_Data.Rows[i].Cells[valueIndex].Value.ToString(), out value);
                    _sum = _sum + value;
                }
                lblNo.Text = dgv_Data.Rows.Count.ToString();
                lblValue.Text = _sum.ToString();
            }

        }
        private async void btnLoad_Click(object sender, EventArgs e)
        {

            if (int.TryParse(cboworker.SelectedValue.ToString(), out _workerID))
            {
                await LoadRequestedDataAsync();
            }

        }

        private async Task SendToExcelAsync()
        {
            var excel = new Excel();
            await Task.Run(() => excel.ToExcel(dgv_Data.DataSource, 0));

            imgLoading.Invoke((MethodInvoker)delegate
            {
                imgLoading.Visible = false;
            });
        }

        private async void btnExcel_Click(object sender, EventArgs e)
        {
            imgLoading.Visible = true;
            await SendToExcelAsync();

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
            LoadSUpplierData();
            _isLoaded = true;
        }



        private async void cboworker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isLoaded) return;

            imgLoading.Visible = true;

            if (int.TryParse(cboworker.SelectedValue.ToString(), out _workerID))
            {
                await LoadRequestedDataAsync();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            _year = Convert.ToInt32(comboBox1.SelectedItem);
        }
    }
}
