using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HairDresser.UC
{
    public partial class AddSuppliers : UserControl
    {
        public AddSuppliers()
        {
            InitializeComponent();
        }
        Classes.Suppliers ClsSupp = new Classes.Suppliers();
        private void btn_Save_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            ClsSupp.Name = txtName.Text;
            ClsSupp.Phone =txtPhone.Text;
           if(ClsSupp.Add())
           {
                txtName.Clear();
                txtPhone.Clear();
                this.Cursor = Cursors.Default;
           }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            ClsSupp.ID =Convert.ToInt32( txtID.Text);
            ClsSupp.Delete();

        }
    }
}
