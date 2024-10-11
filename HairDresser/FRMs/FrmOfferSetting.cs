using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HairDresser.FRMs
{
    public partial class FrmOfferSetting : Form
    {
        public FrmOfferSetting()
        {
            InitializeComponent();
        }

        Classes.Offers clsOffer = new Classes.Offers();
        public int OfferID { get; set; }
        private void FrmOfferSetting_Load(object sender, EventArgs e)
        {
            FillDataGrid();
            clsOffer.GetRecordOffer();
            txtCountServices.Text = clsOffer.CountService.ToString();
            txtPeroid.Text = clsOffer.PeriodOffer.ToString();
            txtValueOffer.Text = clsOffer.ValueOffer.ToString();
            OfferID = clsOffer.OfferID;
            if (clsOffer.Actavition == true)
            {
                chb_Vaildation.Checked = true;
            }
            else
            {
                chb_Vaildation.Checked = false;
            }

        }
        void FillDataGrid()
        {
            DataTable dt = clsOffer.GetAllItemsToOffer();
            dataGridView1.DataSource = dt;
            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[5].Visible = false;
            dataGridView1.Columns[6].Visible = false;


        }
        private void chb_Vaildation_CheckedChanged(object sender, EventArgs e)
        {
            clsOffer.OfferID = OfferID;
            if (chb_Vaildation.Checked)
            {                
                clsOffer.ActivateOffer(chb_Vaildation.Checked);
                chb_Vaildation.Text = "العرض مفعل";
            }
            else
            {
                clsOffer.ActivateOffer(chb_Vaildation.Checked);
                chb_Vaildation.Text = "العرض غير مفعل";
            }
        }
                         
        void textRead(bool _ReadOn)
        {
            txtCountServices.ReadOnly = _ReadOn;
            txtPeroid.ReadOnly = _ReadOn;
            txtValueOffer.ReadOnly = _ReadOn;
            txtValueOffer.Focus();
            txtValueOffer.SelectAll();
            btnOpenUpdate.Enabled = _ReadOn;
        }

        private void btnOpenUpdate_Click(object sender, EventArgs e)
        {
            textRead(false);
        }
        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtValueOffer_KeyPress(object sender, KeyPressEventArgs e)
        {
            char sp = Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            if(!char.IsDigit(e.KeyChar) && e.KeyChar!=(char)8 && e.KeyChar != sp)
            {
                e.Handled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Classes.Products clsProducts = new Classes.Products();
            FrmChooseData frmChos = new FrmChooseData();
            frmChos.LoadData = clsProducts.GetAllProducts();
            if (Properties.Settings.Default.Lang == "ar-eg")
                frmChos.lblTitel.Text = "اختار المنتج ";
            else if (Properties.Settings.Default.Lang == "en")
                frmChos.lblTitel.Text = "Choose Services";
            frmChos.ShowDialog();            
            int CategoryID,ServiceID;
            int.TryParse(frmChos.Dgv_GetData.CurrentRow.Cells["Category"].Value.ToString(), out CategoryID);
            int.TryParse(frmChos.Dgv_GetData.CurrentRow.Cells["Code Product"].Value.ToString(), out ServiceID);
            //int.TryParse(frmChos.Dgv_GetData.CurrentRow.Cells["Cateogry"].Value.ToString(), out Stock);
            clsOffer.CatgyID = CategoryID;
            clsOffer.ServcID = ServiceID;
            if (clsOffer.AddService())
            {
                MessageBox.Show("تمت اضافة الخدمة من ضمن خدمات العرض", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FillDataGrid();
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int _category, _sevice;
            int.TryParse(dataGridView1.CurrentRow.Cells["Category"].Value.ToString(), out _category);
            int.TryParse(dataGridView1.CurrentRow.Cells["Code Product"].Value.ToString(), out _sevice);
            clsOffer.CatgyID = _category;
            clsOffer.ServcID = _sevice;
            clsOffer.OfferID = OfferID;
            if (MessageBox.Show("هل متأكد من ألغاء الخدمة ؟؟", "تنبية", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (clsOffer.Delete())
                {
                    FillDataGrid();
                }
            }
            
        }

        private void btnSaveUpdate_Click(object sender, EventArgs e)
        {
            int _NoService, _Period;
            decimal _ValueO;
            int.TryParse(txtCountServices.Text, out _NoService);
            int.TryParse(txtPeroid.Text, out _Period);
            decimal.TryParse(txtValueOffer.Text, out _ValueO);
            clsOffer.OfferID = OfferID;
            clsOffer.ValueOffer = _ValueO;
            clsOffer.CountService = _NoService;
            clsOffer.PeriodOffer = _Period;
            if (clsOffer.UpdateProperties())
            {
                textRead(true);
                MessageBox.Show("تم التعديل بنجاح", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }
    }
}
