using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HairDresser.Services;
using HairDresser.Classes;
using System.Data.SqlClient;

namespace HairDresser.UC
{
    public partial class AddWithDrawOM : UserControl
    {
        public AddWithDrawOM()
        {
            InitializeComponent();
        }
        Classes.Purcheres ClsPur = new Classes.Purcheres();

        public int ProductID { get; set; }
        public int WorkerID { get; set; }
       
        public int ID_OM { get; set; }
        public decimal AvailableQte { get; set; }
        //public string Notes { get; set; }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            int qte;
            int.TryParse(txtQte.Text, out qte);
            ClsPur.ProductID = ProductID;
            ClsPur.Qte =qte;
            ClsPur.WorkerID = WorkerID;
            clsPur.notes = txtNotes.Text;
            ClsPur.DateWithdarwOM = dTPWithdraw.Value.ToShortDateString();
            if(txtQte.Text!=string.Empty && ProductID !=0 && WorkerID != 0)
            {

                if (AvailableQte >= qte)
                {
                    if (ClsPur.AddWithdrawOM())
                    {
                        txtMateral.Clear();
                        txtQte.Clear();
                        txtWorker.Clear();
                        txtNotes.Clear();
                        dTPWithdraw.Value = DateTime.Now;
                        ProductID = 0;
                        WorkerID = 0;
                        this.Cursor = Cursors.Default;
                    }
                }
                else
                {
                    MessageBox.Show("الكمية المطلوبة اكبر من الكمية المتاحة");
                }
                
            }
            else
            {
                MessageBox.Show("من فضلك اكمل البيانات");
            }
           
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            ClsPur.ID_OMWith =Convert.ToInt32( txtID.Text);
            //ClsPur.Delete();

        }
        Classes.Purcheres clsPur = new Classes.Purcheres();

        private void btnChooseProduct_Click(object sender, EventArgs e)
        {
            FRMs.FrmChooseData frmChoose = new FRMs.FrmChooseData();
            frmChoose.LoadData = clsPur.GetOperatingMaterial();
            frmChoose.lblTitel.Text = "اختر المنتجات";
            frmChoose.ShowDialog();
            AvailableQte = Convert.ToDecimal( frmChoose.Dgv_GetData.CurrentRow.Cells["P_StockOnHand"].Value);
            //decimal.TryParse(
            //    frmChoose.Dgv_GetData.CurrentRow.Cells["CurrentStock"].Value?.ToString(),
            //    out AvailableQte
            //);

            if (AvailableQte > 0)
            {
                txtMateral.Text = frmChoose.Dgv_GetData.CurrentRow.Cells[1].Value.ToString();
                ProductID = (Int32)frmChoose.Dgv_GetData.CurrentRow.Cells["CodeProduct"].Value;

            }else
            {
                MessageBox.Show("هذا المنتج لا يوجد له كمية متاحة للتشغيل", "Attention");
            }

        }
        //Worker clsWorker = new Worker();
        SqlConnection _connectionDB = new SqlConnection(Connection.connection_string);
        WorkerService _workerService = new WorkerService(Connection.Connect());
        private  void btnChooseWorker_Click(object sender, EventArgs e)
        {
            FRMs.FrmChooseData frmChoose = new FRMs.FrmChooseData();
            frmChoose.LoadData =  _workerService.GetAllWorkers();
            frmChoose.lblTitel.Text = "اختر العامل";
            frmChoose.ShowDialog();
            txtWorker.Text = frmChoose.Dgv_GetData.CurrentRow.Cells["الأسم"].Value.ToString();
            WorkerID = (Int32)frmChoose.Dgv_GetData.CurrentRow.Cells[0].Value ;
        }

        private void txtQte_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
        }

        private void AddWithDrawOM_Load(object sender, EventArgs e)
        {

        }
    }
}
