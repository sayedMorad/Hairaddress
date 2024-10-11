using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HairDresser.Classes;
using HairDresser.Services;
using System.Data.SqlClient;

namespace HairDresser.UC
{
    public partial class AddWorker : UserControl
    {
        private readonly WorkerService _workerService;
        private Worker _worker;
        public SqlConnection connection= new SqlConnection(Connection.connection_string);
        public AddWorker()
        {
            InitializeComponent();
            _workerService = new WorkerService(connection); // Initialize with a valid connection
        }
        public int ID { get; set; }
        public bool IsNew { get; set; }
        public ExpGrid frm;
        private void AddWorker_Load(object sender, EventArgs e)
        {
            FillComboBox(); 
            if (IsNew)
            {
                btn_Delete.Enabled = false;
                _worker = new Worker();
            }
            else
            {
                btn_Delete.Enabled = true;
                txtID.Text = ID.ToString();
                LoadWorkerData();
                //Fill();
            }

        }
       
        private void LoadWorkerData()
        {
            try
            {
                _worker = _workerService.GetWorkerById(ID);
                if (_worker != null)
                {
                    txtName.Text = _worker.Name;
                    txtJob.Text = _worker.Job;
                    txtCivilID.Text = _worker.CivilID;
                    txtCardBank.Text = _worker.BankNo;
                    txtPassport.Text = _worker.Passport;
                    txtPhone.Text = _worker.Phone;
                    txtSalary.Text = _worker.Salary.ToString();
                    txtBankSalary.Text = _worker.BankSalary.ToString();
                    comboBox1.SelectedValue = _worker.Nationalty;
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
        
        private void FillComboBox()
        {
            try
            {
                comboBox1.DataSource = _workerService.GetNationalities();
                comboBox1.DisplayMember = "Nationlty";
                comboBox1.ValueMember = "Code";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading nationalities: {ex.Message}");
            }
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            //{
            //    e.Handled = true;

            //}
            e.Handled = !char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back;
        }

        private void txtCivilID_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
                //e.Handled = true;
            e.Handled = !char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back;
        }

        private void txtBankSalary_KeyPress(object sender, KeyPressEventArgs e)
        {
            //char sp = char.Parse(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            //if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != sp)
            //    e.Handled = true;
            char sp = char.Parse(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            e.Handled = !char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != sp;
        }

        private void txtSalary_KeyPress(object sender, KeyPressEventArgs e)
        {
            char sp = char.Parse(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            //if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != sp)
            //    e.Handled = true;
            //char sp = char.Parse(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            e.Handled = !char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != sp;
        }

     
        private async void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                PopulateWorkerFromInput();

                if (IsNew)
                {
                    if (await _workerService.AddWorkerAsync(_worker))
                    {
                        ClearUc();
                        MessageBox.Show("Worker added successfully.");
                        //this.Dispose();
                        RemoveControlFromParent();
                    }
                }
                else
                {
                    if (await _workerService.UpdateWorkerAsync(_worker))
                    {
                        ClearUc();
                        
                        MessageBox.Show("Worker updated successfully.");
                        RemoveControlFromParent();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving worker: {ex.Message}");
            }
        }

        private void RemoveControlFromParent()
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
            }
        }
        private void PopulateWorkerFromInput()
        {
            _worker.Name = txtName.Text;
            _worker.Phone = txtPhone.Text;
            _worker.Passport = txtPassport.Text;
            _worker.Salary = decimal.TryParse(txtSalary.Text, out var salary) ? salary : 0;
            _worker.BankSalary = decimal.TryParse(txtBankSalary.Text, out var bankSalary) ? bankSalary : 0;
            _worker.Job = txtJob.Text;
            _worker.CivilID = txtCivilID.Text;
            _worker.BankNo = txtCardBank.Text;
            _worker.Nationalty = Convert.ToInt32(comboBox1.SelectedValue);
        }

        void ClearUc()
        {
            txtID.Clear();
            txtName.Clear();
            txtPhone.Clear();
            txtPassport.Clear();
            txtSalary.Clear();
            txtBankSalary.Clear();
            txtCivilID.Clear();
            txtJob.Clear();
            txtCardBank.Clear();
            comboBox1.SelectedIndex = -1;

        }


        public void LoadWorkerDetails(int workerId)
        {
            // الحصول على تفاصيل العامل من المستودع
            //var worker = _workerRepository.GetWorker(workerId);
            var worker = _workerService.GetWorkerById(workerId);
            if (worker == null)
            {
                MessageBox.Show("Worker not found.");
                return;
            }

            // تعبئة الحقول بالبيانات
            txtID.Text = worker.ID.ToString();
            txtName.Text = worker.Name;
            txtPhone.Text = worker.Phone;
            txtPassport.Text = worker.Passport;
            txtSalary.Text = worker.Salary.ToString();
            txtBankSalary.Text = worker.BankSalary.ToString();
            txtJob.Text = worker.Job;
            txtCivilID.Text = worker.CivilID;
            txtCardBank.Text = worker.BankNo;
            comboBox1.SelectedValue = worker.Nationalty;
        }
    

    private async void btn_Delete_Click(object sender, EventArgs e)
        {
            int IdWorker = int.Parse(txtID.Text);
            //clsWorker.Delete();
            try
            {
                if (await _workerService.DeleteWorkerAsync(IdWorker))
                {
                    MessageBox.Show("Worker deleted successfully.");
                    ClearUc();
                    //this.Dispose();
                    RemoveControlFromParent();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting worker: {ex.Message}");
            }
        }
    }
}
