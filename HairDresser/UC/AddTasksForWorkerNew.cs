using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using HairDresser.Classes;
using HairDresser.FRMs;
using HairDresser.Services;

namespace HairDresser.UC
{
    public partial class AddTasksForWorkerNew : UserControl
    {
        private readonly WorkerService _workerService;
        private readonly DataTable _tasksTable = new DataTable();
        private int _selectedWorkerId;
        private DataTable _availableServices;

        public AddTasksForWorkerNew()
        {
            InitializeComponent();
            SqlConnection con = new SqlConnection(Connection.connection_string);
            _workerService = new WorkerService( con );
            InitializeTaskTable();
            this.Load += AddTasksForWorkerNew_Load;
        }

        private async void AddTasksForWorkerNew_Load(object sender, EventArgs e)
        {
            await LoadWorkersAsync();
            
            ResetWorkerSelection();
        }

        private async Task LoadWorkersAsync()
        {
            try
            {
                DataTable dtWorkers =  _workerService.GetAllWorkers();
                if (dtWorkers != null && dtWorkers.Rows.Count > 0)
                {
                    cmboxWorker.DataSource = dtWorkers;
                    cmboxWorker.DisplayMember = "الأسم";
                    cmboxWorker.ValueMember = "الكود";
                    cmboxWorker.SelectedIndex = -1;
                }
                else
                {
                    MessageBox.Show("لا توجد بيانات للعاملة.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء تحميل بيانات العاملة: {ex.Message}");
            }
        }

        private async Task LoadAvailableServicesAsync()
        {
            try
            {
                _availableServices = await _workerService.GetServesForDateTaskWorkerAsync(dtPFrom.Value, dTPTo.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء تحميل الخدمات المتاحة: {ex.Message}");
            }
        }

        private void InitializeTaskTable()
        {
            _tasksTable.Columns.Add("رقم الطلب", typeof(int));
            _tasksTable.Columns.Add("الخدمة المقدمة", typeof(string));
            _tasksTable.Columns.Add("السعر", typeof(decimal));
            _tasksTable.Columns.Add("الكمية", typeof(int));
            _tasksTable.Columns.Add("اسم العميل", typeof(string));
            _tasksTable.Columns.Add("كود الخدمة", typeof(int));
            _tasksTable.Columns.Add("التاريخ", typeof(string));
            _tasksTable.Columns.Add("تابعه لعرض", typeof(bool));

            dataGridView1.DataSource = _tasksTable;
            dataGridView1.Columns["كود الخدمة"].Visible = false;
            dataGridView1.Columns["تابعه لعرض"].Visible = false;
        }

        private void ResetWorkerSelection()
        {
            _selectedWorkerId = 0;
            cmboxWorker.SelectedIndex = -1;
            lblNationalty.Text = "";
            lblName.Text = "";
            lblJob.Text = "";
            lblCivil.Text = "";
            lblPhone.Text = "";
        }

        private void cmboxWorker_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmboxWorker.SelectedValue != null && cmboxWorker.SelectedItem is DataRowView drv)
                {
                    if (int.TryParse(cmboxWorker.SelectedValue.ToString(), out int workerId))
                    {
                        _selectedWorkerId = workerId;
                        lblNationalty.Text = drv["الجنسية"]?.ToString() ?? "";
                        lblName.Text = drv["الأسم"]?.ToString() ?? "";
                        lblJob.Text = drv["الوظيفة"]?.ToString() ?? "";
                        lblCivil.Text = drv["الهوية"]?.ToString() ?? "";
                        lblPhone.Text = drv["الهاتف"]?.ToString() ?? "";
                    }
                }
                else
                {
                    ResetWorkerSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء تحديد العاملة: {ex.Message}");
            }
        }

        private async void btnAddService_Click(object sender, EventArgs e)
        {
            try
            {
                await LoadAvailableServicesAsync();
                FrmChooseData frm = new FrmChooseData
                {

                    LoadData = _availableServices
                };

                frm.lblTitel.Text = Properties.Settings.Default.Lang == "ar-eg" ? "اختار الخدمة " : "Choose Services";

                if (frm.ShowDialog() == DialogResult.OK && frm.SelectedServiceRow != null)
                {
                    DataRow selectedService = frm.SelectedServiceRow;

                    int orderId = Convert.ToInt32(selectedService["OrderDetailsId"]);

                    if (_tasksTable.AsEnumerable().Any(row => row.Field<int>("رقم الطلب") == orderId))
                    {
                        MessageBox.Show("هذه الخدمة مضافة بالفعل.");
                        return;
                    }

                    DataRow newRow = _tasksTable.NewRow();
                    // تعيين القيم بشكل يدوي
                    newRow["رقم الطلب"] = orderId; // أو أي قيمة أخرى مناسبة
                    newRow["الخدمة المقدمة"] = selectedService["ProductName"]; // تأكد من استخدام الاسم الصحيح
                    newRow["السعر"] = Convert.ToDecimal(selectedService["UnitPrice"]); // تأكد من استخدام الاسم الصحيح
                    newRow["الكمية"] = Convert.ToInt32(selectedService["Quantity"]); // تأكد من استخدام الاسم الصحيح
                    newRow["اسم العميل"] = selectedService["CustomerName"]; // تأكد من استخدام الاسم الصحيح
                    newRow["كود الخدمة"] = Convert.ToInt32(selectedService["ProductId"]); // تأكد من استخدام الاسم الصحيح
                    newRow["التاريخ"] = selectedService["OrderDate"];//.ToString("yyyy-MM-dd"); // أو أي تاريخ مناسب
                    newRow["تابعه لعرض"] = selectedService["OfferOrder"];
                   // newRow.ItemArray = selectedService.ItemArray.Clone() as object[];
                    _tasksTable.Rows.Add(newRow);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء إضافة الخدمة: {ex.Message}");
            }
        }

        private async void btnSaveTasks_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedWorkerId == 0)
                {
                    MessageBox.Show("من فضلك اختر العاملة.");
                    cmboxWorker.Focus();
                    return;
                }

                if (_tasksTable.Rows.Count == 0)
                {
                    MessageBox.Show("من فضلك أضف خدمات إلى قائمة المهام.");
                    return;
                }

                foreach (DataRow row in _tasksTable.Rows)
                {
                    decimal PriceTask; 
                    if (Convert.ToBoolean(row["تابعه لعرض"]))
                    {
                        PriceTask = 2;
                    }
                    else
                    {
                        PriceTask = Convert.ToDecimal(row["السعر"]);
                    }
                    WorkerTask workerTask = new WorkerTask
                    {
                        WorkerId = _selectedWorkerId,
                        OrderDetailsId = Convert.ToInt32(row["رقم الطلب"]),
                        ProductId = Convert.ToInt32(row["كود الخدمة"]),
                        Quantity = Convert.ToInt32(row["الكمية"]),
                        AmountTask = PriceTask,
                        ExecutionDate = Convert.ToDateTime(row["التاريخ"]).ToString(),
                        Remarks = "",
                        IsTransferred = false,
                        CreateBy = User.CurrentUserID
                    };

                    await _workerService.SaveWorkerTaskAsync(workerTask);
                }

                MessageBox.Show($"تمت إضافة الخدمات لحساب العاملة {lblName.Text}.");
                _tasksTable.Clear();
                await LoadAvailableServicesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء حفظ المهام: {ex.Message}");
            }
        }

        private void btnAddOtherTask_Click(object sender, EventArgs e)
        {
            try
            {
                AddOtherTaskWorker frm = new AddOtherTaskWorker();
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء إضافة مهمة أخرى: {ex.Message}");
            }
        }

        private void حذفالخدمةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
                {
                    dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء حذف الخدمة: {ex.Message}");
            }
        }
    }
}