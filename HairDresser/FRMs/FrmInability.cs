using HairDresser.Classes;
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
    public partial class FrmInability : Form
    {
        public FrmInability()
        {
            InitializeComponent();
        }
        InabilitySheft clsInbility = new InabilitySheft();
        public int ShiftId { get; set; }
        public decimal InabilityAmount { get; set; }
        public string  CasherName { get; set; }
        int ID;
        bool IsNew = true;
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void ClearFrm()
        {
            txtValue.Clear();
            cboSheft.SelectedIndex = -1;
            cboWorker.SelectedIndex = -1;
            cboType.SelectedIndex = -1;
            txtShiftCode.Clear();
            txtMarker.Clear();
        }

        private void txtValue_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            char ck = Convert.ToChar( System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            if(e.KeyChar != (char)8 && !char.IsDigit(e.KeyChar)&& e.KeyChar!= ck)
            {
                e.Handled = true;
            }
        }
        void LoadComboboxData()
        {
            User clsUser = new User();
            
            DataTable dt = clsUser.GetAll();
            cboWorker.DataSource = dt;
            cboWorker.ValueMember = "الرقم";
            cboWorker.DisplayMember = "الاسم";
            DataTable dtShift = clsInbility.GetAllType();
            cboType.DataSource = dtShift;
            cboType.DisplayMember = "النوع";
            cboType.ValueMember = "Code";

        }
        public Boolean checktheShift()
        {
            DataTable dt =clsInbility.GetAll();
            bool filterRow = dt.AsEnumerable().Any(a => a.Field<int>("كود الشيفت") == ShiftId);

            if (filterRow)
            {
                btnSave.Text = "تعديل";
                IsNew = false;
                DataRow foundShift = dt.AsEnumerable().FirstOrDefault( a => a.Field<int>("كود الشيفت") == ShiftId );                
                txtMarker.Text = foundShift["ملاحظات"].ToString();
                dateTimePicker1.Value = Convert.ToDateTime(foundShift["التاريخ"].ToString());
                cboWorker.SelectedValue = Convert.ToInt32(foundShift["كود المستخدم"].ToString());
                cboType.SelectedValue = Convert.ToInt32(foundShift["نوع العجز"].ToString());
                ID= Convert.ToInt32(foundShift["Code"].ToString());
                txtValue.Text = foundShift["قيمة العجز"].ToString();
                return true;
            }
            else
            {                
                int index =  cboWorker.FindString(CasherName);
                cboWorker.SelectedIndex = index;
                txtValue.Focus();
                return false;
            }
        }
        private void FrmInability_Load(object sender, EventArgs e)
        {
            LoadComboboxData();
            checktheShift();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int type, users, sheft;
            int.TryParse(txtShiftCode.Text.ToString(), out sheft);
            clsInbility.Amount =Convert.ToDouble(txtValue.Text);
            clsInbility.Remark = txtMarker.Text;
            int.TryParse( cboType.SelectedValue.ToString(),out type);
            clsInbility.DateInbaility = dateTimePicker1.Value.ToShortDateString();
            int.TryParse(cboWorker.SelectedValue.ToString(), out users);
         
            clsInbility.userId = users;
            clsInbility.SheftID = sheft;
            clsInbility.TypeInability = type;
            if (IsNew)
            {
                if (clsInbility.Add())
                {

                    clsInbility.UpdateTblBoxShift();
                    ClearFrm();

                    MessageBox.Show("تمت اضافة العجز");
                }
            }
            else
            {
                clsInbility.ID = ID;
               if (clsInbility.Update())
               {
                  
                    clsInbility.UpdateTblBoxShift();
                    ClearFrm();

                    MessageBox.Show("تمت التعديل");
               }
            }
           
        }

        private void cboSheft_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtShiftCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ck = Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            if (e.KeyChar != (char)8 && !char.IsDigit(e.KeyChar) && e.KeyChar != ck)
            {
                e.Handled = true;
            }
        }

        private void txtShiftCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int ShiftCode;
                int.TryParse(txtShiftCode.Text, out ShiftCode);
                ShiftId = ShiftCode;
                if (checktheShift())
                {
                    btnSave.Focus();
                }
                else
                {
                    txtValue.Focus();
                }
            }
        }
    }
}
