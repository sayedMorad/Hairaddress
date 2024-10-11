using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using HairDresser.Classes;
using HairDresser.FRMs;
using HairDresser.Services;
using UserControls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HairDresser.UC
{
    public partial class ExpGrid : UserControl, ILoadable
    {
        [Flags]
        public enum TargetName
        {
            Revenue = 1,
            Project = 2,
            Purchases = 3,
            Expenses = 4,
            Customer = 5,
            Worker = 6,
            OperatingMaterial = 7,
            TaskWorker = 8
        };

        public event EventHandler AddClick;
        public event EventHandler UpdateClick;

        public DataTable LoadData { get; private set; }
        private DataView dataView;
        private readonly Purcheres _purchases = new Purcheres();
        public SqlConnection _connectionDb= new SqlConnection(Connection.connection_string);
        private readonly WorkerService _workerService;//= new WorkerService(_connectionDb);
        
        public ExpGrid()
        {
            InitializeComponent();
            _workerService = new WorkerService(_connectionDb);
            filter1.FilterTextChanged += Filter1_FilterTextChanged;
        }

        private void Filter1_FilterTextChanged(object sender, EventArgs e)
        {
            if (LoadData == null) return;

            string filterExpression = BuildFilterExpression();
            dataView = new DataView(LoadData) { RowFilter = filterExpression };
            dgv_Data.DataSource = dataView;
        }

        public void SetLoadData(DataTable dataTable)
        {
            LoadData = dataTable ?? throw new ArgumentNullException(nameof(dataTable), "DataTable cannot be null.");
            dgv_Data.DataSource = LoadData;
        }

        public TargetName FormName { get; set; }

        public Filter FilterText => filter1;

        public async Task LoadRequestedDataAsync()
        {
            try
            {
                // إظهار مؤشر التحميل
                //progressBar.Visible = true;
                Cursor = Cursors.WaitCursor;

                LoadData = await GetDataByFormNameAsync();
                //dgv_Data.Invoke((MethodInvoker)(() => dgv_Data.DataSource = LoadData));
                //this.BeginInvoke((Action)(() =>
                //{
                //    dgv_Data.DataSource = LoadData;
                //}));
                dgv_Data.DataSource = LoadData;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // إخفاء مؤشر التحميل
                //progressBar.Visible = false;
                Cursor = Cursors.Default;
            }
        }

        private async Task<DataTable> GetDataByFormNameAsync()
        {
            switch (FormName)
            {
                case TargetName.Purchases:
                    return _purchases.GetAll();

                case TargetName.Expenses:
                    var expenses = new Expenses { LocalCon = new SqlConnection(Connection.connection_string) };
                    return expenses.GetAll();

                case TargetName.Customer:
                    var customer = new Customer();
                    return customer.GetAll();

                case TargetName.Worker:  
                    return _workerService.GetAllWorkers();

                case TargetName.OperatingMaterial:
                    return _purchases.GetOperatingMaterial();

                case TargetName.TaskWorker:
                    return await _workerService.GetAllTasks();

                default:
                    throw new InvalidOperationException("Invalid FormName");
            }
        }

        private string BuildFilterExpression()
        {
            if (string.IsNullOrWhiteSpace(filter1.Text) || filter1.Text == filter1.EmptyStringText)
            {
                return string.Empty;
            }

            var filterConditions = LoadData.Columns.Cast<DataColumn>()
                .Select(GetFilterCondition)
                .Where(condition => !string.IsNullOrEmpty(condition))
                .ToList();

            return string.Join(" OR ", filterConditions);
        }

        private string GetFilterCondition(DataColumn column)
        {
            string columnName = column.ColumnName;
            string filterText = filter1.Text;

            if (column.DataType == typeof(string))
            {
                return $"[{columnName}] LIKE '{filterText}%'";
            }
            else if (column.DataType == typeof(DateTime))
            {
                if (DateTime.TryParse(filterText, out DateTime date))
                {
                    return $"[{columnName}] >= '{date.ToShortDateString()}' AND [{columnName}] < '{date.AddDays(1).ToShortDateString()}'";
                }
            }
            else if (column.DataType == typeof(int) || column.DataType == typeof(long))
            {
                if (long.TryParse(filterText, out long value))
                {
                    return $"[{columnName}] = {value}";
                }
            }

            return null;
        }

        private void dgv_Data_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                if (dgv_Data.CurrentRow == null) return;

                var idCell = dgv_Data.CurrentRow.Cells["الكود"];
                if (idCell == null || idCell.Value == null) return;
               
                int workerId;
                int.TryParse(idCell.Value.ToString(), out workerId);

                
                switch (FormName)
                {
                    case TargetName.Worker:
                        if (workerId<0)
                        {
                            MessageBox.Show("Invalid ID");
                            return;
                        }

                        OpenWorkerDetails(workerId);
                        break;
                    case TargetName.TaskWorker:
                        var idCellOrder = dgv_Data.CurrentRow.Cells["كود الاوردر"];
                        if (idCellOrder == null || idCellOrder.Value == null) return;
                        if (!int.TryParse(idCellOrder.Value.ToString(), out int orderdetailsId))
                        {
                            MessageBox.Show("Invalid ID");
                            return;
                        }
                        OpenTaskWorkerDetails(workerId, orderdetailsId);
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

        }

        private void OpenWorkerDetails(int workerId)
        {
            var addWorkerControl = new AddWorker
            {
                IsNew = false,
                ID = workerId,
                Dock = DockStyle.Fill,
                Visible = true
            };

            try
            {
                addWorkerControl.LoadWorkerDetails(workerId);
                TaskWorker.GetTaskWorker.clearPanel();
                TaskWorker.GetTaskWorker.pnlMainSource.Controls.Add(addWorkerControl);
                addWorkerControl.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenTaskWorkerDetails(int idWorker, int idOrder)
        {
            var updateTaskWorkerForm = new FrmUpdateTaskWorker();

            updateTaskWorkerForm.LoadWorkerTaskData(idWorker, idOrder);
            updateTaskWorkerForm.ShowDialog();
            RefreshData();
        }

        public async void RefreshData()
        {
            try
            {
                await LoadRequestedDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while refreshing data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}