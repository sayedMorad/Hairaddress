using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using HairDresser.Classes;

namespace HairDresser.FRMs
{
    public partial class FrmManageUser : Form
    {
        public FrmManageUser()
        {
            InitializeComponent();
            if (User.CurrentUserLevel != 1)
            {
                btnAddUser.Enabled = false;
                button3.Enabled = false;
            }
            else
            {
                btnAddUser.Enabled = true;
                button3.Enabled = true;
            }
        }
        public DataTable LoadData = new DataTable();
        User clsUser = new User();
        // uc.ucAddUser userco = new uc.ucAddUser();

        private void FrmUsersMang_Load(object sender, EventArgs e)
        {
            LoadData = clsUser.GetAll();
            DGV_LoadU.DataSource = LoadData;

        }


        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {

                LoadData = clsUser.SearchUser(txtSearch.Text);
                //DGV_LoadU.DataSource = null;
                DGV_LoadU.DataSource = LoadData;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            FrmAddUser frmAdd = new FrmAddUser();

            frmAdd.ShowDialog();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmAddUser frmUpdate = new FrmAddUser();
            int iduser = Convert.ToInt32(DGV_LoadU.CurrentRow.Cells[0].Value);
            if (User.CurrentUserID == iduser)
            {
                frmUpdate.ComboBox1.Enabled = false;
                frmUpdate.IdUser = iduser;
                frmUpdate.frmName = "UpDate";
                //  frmUpdate.Pw = DGV_LoadU.CurrentRow.Cells["us_Password"].Value.ToString();
                frmUpdate.ShowDialog();
                LoadData = clsUser.GetAll();
                DGV_LoadU.DataSource = LoadData;
            }
            else
            {
                MessageBox.Show("ليس من حقك تغيير بيانات هذا المستخدم", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد حذف هذا المستخدم بالفعل ؟", "تنبية", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int idu;
                int.TryParse(DGV_LoadU.CurrentRow.Cells[0].Value.ToString(), out idu);
                clsUser.ID = idu;
                if (clsUser.Delete())
                {
                    LoadData = clsUser.GetAll();
                    DGV_LoadU.DataSource = LoadData;
                }
            }
        }

        private void DGV_LoadU_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
