using HairDresser.Classes;
using HairDresser.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HairDresser.FRMs
{
    public partial class FrmUpdateTaskWorker : Form
    {
        private readonly WorkerService _workerService;
       
        private WorkerTask _workerTask;
        public FrmUpdateTaskWorker()
        {
            InitializeComponent();
            SqlConnection connectionDb = new SqlConnection(Connection.connection_string);
            _workerService = new WorkerService(connectionDb);
        }

        Classes.Worker clsWorker = new Classes.Worker();
        public int WorkerID {get; set;}
        public int OrderDetailsID { get; set; }
        public decimal AmountTask { get; set; }


        void fillCmbx()
        {
            Classes.Products _products = new Classes.Products();
            cbx_Worker.DataSource = _workerService.GetAllWorkers();//clsWorker.GetAll();
            cbx_Worker.DisplayMember = "الأسم";
            cbx_Worker.ValueMember = "الكود";
            DataTable dtOrderDetail = _products.GetAll(); // clsWorker.GetDetailsOrder();
            cbx_OrderDetails.DataSource = dtOrderDetail;
            cbx_OrderDetails.DisplayMember = "اسم الخدمة";
            cbx_OrderDetails.ValueMember = "Code Product";
        }
        public void LoadWorkerTaskData(int workerId,int orderId)
        {
            try
            {
                _workerTask = _workerService.GetWorkerTaskById(workerId,orderId);
                if (_workerTask != null)
                {
                    cbx_Worker.SelectedValue = _workerTask.WorkerId;
                    cbx_OrderDetails.SelectedValue = _workerTask.ProductId;
                    lblQty.Text = _workerTask.Quantity.ToString();
                    dateTimePicker1.Value = DateTime.Parse(_workerTask.ExecutionDate);
                    AmountTask = _workerTask.AmountTask;
                    WorkerID = _workerTask.IdWorkerOld_update;
                    OrderDetailsID = _workerTask.IdOrderDetailsOld_update;

                    //txtPassport.Text = _workerTask.IdWorkerOld_update;
                    //txtPhone.Text = _workerTask.IdOrderDetailsOld_update;

                    //txtSalary.Text = _workerTask.Salary.ToString();
                    //txtBankSalary.Text = _workerTask.BankSalary.ToString();
                    //comboBox1.SelectedValue = _workerTask.Nationalty;
                }
                else
                {
                    MessageBox.Show("Worker not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading worker data: {ex.Message}");
            }
        }
        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                //clsWorker.ID = WorkerID;
                //clsWorker.IdOrderDetails = OrderDetailsID;
                await _workerService.DeleteWorkerTaskAsync(WorkerID,OrderDetailsID);
                this.Close();
            }
            catch(Exception ex)
            {
                // التعامل مع الاستثناءات
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void FrmUpdateTaskWorker_Load(object sender, EventArgs e)
        {
            fillCmbx();
            cbx_OrderDetails.SelectedValue = _workerTask.ProductId; // OrderDetailsID;
            cbx_Worker.SelectedValue = WorkerID;

        }
        
        private void PopulateWorkerTaskFromInput()
        {
            int idWorker, details;
            int.TryParse(cbx_Worker.SelectedValue.ToString(), out idWorker);
            int.TryParse(cbx_OrderDetails.SelectedValue.ToString(), out details);
            _workerTask.WorkerId = idWorker;
            _workerTask.OrderDetailsId = OrderDetailsID;
            _workerTask.ProductId = details;
            _workerTask.Quantity = int.TryParse(lblQty.Text, out var qty) ? qty : 0;
           // _workerTask.BankSalary = decimal.TryParse(txtBankSalary.Text, out var bankSalary) ? bankSalary : 0;
            _workerTask.IdWorkerOld_update = WorkerID;
            _workerTask.IdOrderDetailsOld_update = OrderDetailsID;
            _workerTask.ExecutionDate = dateTimePicker1.Value.ToShortDateString();
           // _workerTask.Nationalty = Convert.ToInt32(comboBox1.SelectedValue);
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {

            //clsWorker.ID = WorkerID;
            //clsWorker.IdOrderDetails = OrderDetailsID;
            ////clsWorker.dateCreate = dateTimePicker1.Value.ToShortDateString();
            //int Q;
            //int.TryParse(lblQty.ToString(), out Q);
            //clsWorker.Qte =Q;
            PopulateWorkerTaskFromInput();
            if (await _workerService.UpdateWorkerTaskAsync(_workerTask))
               this.Close();
        }
        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
