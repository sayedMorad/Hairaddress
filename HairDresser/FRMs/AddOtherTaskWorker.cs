using HairDresser.Classes;
using HairDresser.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HairDresser.FRMs
{
    public partial class AddOtherTaskWorker : Form
    {
        private readonly WorkerService _workerService;
        public AddOtherTaskWorker()
        {
            Thread.CurrentThread.CurrentUICulture
               = new System.Globalization.CultureInfo(Properties.Settings.Default.Lang);

            InitializeComponent();
            _workerService = new WorkerService(User.CurrentSqlConn); // Initialize with a valid connection
        }
        public int ProId;
        decimal ValueService;
        Worker _worker = new Worker();
       
        //private Worker _worker;
        Classes.Products clsProducts = new Classes.Products();
        private async void AddOtherTaskWorker_Load(object sender, EventArgs e)
        {
           await LoadWorkersAsync();
        }
        private async Task LoadWorkersAsync()
        {
            try
            {
                DataTable dtWorkers =  _workerService.GetAllWorkers();
                if (dtWorkers != null && dtWorkers.Rows.Count > 0)
                {
                    cboWorker.DataSource = dtWorkers;
                    cboWorker.DisplayMember = "الأسم";
                    cboWorker.ValueMember = "الكود";
                    cboWorker.SelectedIndex = -1;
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
       
       
        private void ClearData()
        {
            txtCode.Clear();
            txtService.Clear();
            txtOrderDetails.Clear();
            cboWorker.SelectedIndex = -1;
            txtQty.Clear();
            txtRemark.Clear();

        }
        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int q, ord = 0;
                if (txtOrderDetails.Text == string.Empty)
                    _worker.IdOrderDetails = 0;
                else
                {
                    int.TryParse(txtOrderDetails.Text, out ord);
                }

                int.TryParse(txtQty.Text, out q);
                WorkerTask workerTask = new WorkerTask
                {
                    WorkerId = (Int32)cboWorker.SelectedValue,
                    OrderDetailsId = ord,
                    ProductId = ProId,
                    Quantity = q,
                    AmountTask = ValueService,
                    ExecutionDate = DateTime.Now.ToString(),
                    Remarks = txtRemark.Text,
                    IsTransferred = true,
                    CreateBy = User.CurrentUserID
                };
                await _workerService.SaveWorkerTaskAsync(workerTask);
                MessageBox.Show($"تمت إضافة الخدمات لحساب العاملة {cboWorker.Text}.");
                ClearData();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"خطأ أثناء حفظ المهام: {ex.Message}");
            }            
        }

        private void cboWorker_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
                e.Handled = true;
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtService_Enter(object sender, EventArgs e)
        {
            
        }

        private void txtService_KeyDown(object sender, KeyEventArgs e)
        {
            FrmChooseData frmChos = new FrmChooseData();
            frmChos.LoadData = clsProducts.GetAllProducts();
            frmChos.lblTitel.Text = "اختار المنتج ";
            frmChos.filterBox1.Text = txtService.Text;
            frmChos.ShowDialog();
            txtService.Text = frmChos.Dgv_GetData.CurrentRow.Cells[1].Value.ToString();
            int.TryParse(frmChos.Dgv_GetData.CurrentRow.Cells["Code Product"].Value.ToString(), out ProId);
            decimal.TryParse(frmChos.Dgv_GetData.CurrentRow.Cells["السعر"].Value.ToString(), out ValueService);
        }

        private void txtOrderDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
                e.Handled = true;
        }

        private void AddOtherTaskWorker_DragDrop(object sender, DragEventArgs e)
        {

        }

        private void AddOtherTaskWorker_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop, false) == true)
                e.Effect = DragDropEffects.All;

        }
    }
}
